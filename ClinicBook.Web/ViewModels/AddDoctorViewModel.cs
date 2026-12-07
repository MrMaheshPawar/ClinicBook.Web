using System.ComponentModel.DataAnnotations;

namespace ClinicBook.Web.ViewModels
{
    public class AddDoctorViewModel
    {
        [Required(ErrorMessage = "Doctor name is required")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required")]
        [MaxLength(80)]
        public string Specialization { get; set; } = string.Empty;

        [Range(0, 60, ErrorMessage = "Experience must be between 0 and 60 years")]
        public int ExperienceYears { get; set; }

        [Range(0, 50000, ErrorMessage = "Enter a valid consultation fee")]
        public decimal ConsultationFee { get; set; }

        [MaxLength(300)]
        public string Bio { get; set; } = string.Empty;
    }
}