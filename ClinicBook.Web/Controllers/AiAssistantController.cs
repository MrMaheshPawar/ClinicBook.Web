using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Web.Controllers
{
    public class AiAssistantController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AiAssistantController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AiQuestionRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { reply = "Please describe your symptom or health question." });
            }

            var apiKey = _configuration["GeminiApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500, new { reply = "AI Assistant is not configured yet. Please set GeminiApiKey." });
            }

            var systemPrompt =
                "You are ClinicBook Basic Health & Home-Care Assistant. " +
                "Reply in the exact same language as the user (Marathi, Hindi, or English) using clear, short bullet points. " +
                "STRICT RULES: " +
                "1. NEVER mention any specific doctor names, clinic doctor lists, or hospital names. " +
                "2. Provide safe, practical home remedies (gharguti upay) and immediate self-care steps (kay kele pahije). " +
                "3. Never prescribe specific prescription drugs or mg dosages; only mention general over-the-counter (OTC) categories like ORS for hydration or advise consulting a pharmacist/clinician for basic symptomatic relief. " +
                "4. Always list 1-2 red-flag warning signs when in-person medical care is needed, and end with a brief one-line informational disclaimer.";

            var payload = new
            {
                systemInstruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = request.Message.Trim() } }
                    }
                }
            };

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(25);

                using var httpRequest = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent");

                httpRequest.Headers.Add("x-goog-api-key", apiKey);
                httpRequest.Content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");

                using var response = await client.SendAsync(httpRequest);
                var rawJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return Ok(new { reply = "Assistant is temporarily busy. Please try again in a few seconds." });
                }

                using var doc = JsonDocument.Parse(rawJson);
                var replyText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return Ok(new { reply = replyText ?? "Unable to generate a response right now." });
            }
            catch
            {
                return Ok(new { reply = "Network timeout while reaching AI service. Please try again." });
            }
        }
    }

    public class AiQuestionRequest
    {
        public string Message { get; set; } = string.Empty;
    }
}