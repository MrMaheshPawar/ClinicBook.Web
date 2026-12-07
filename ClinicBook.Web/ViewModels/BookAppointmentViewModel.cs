using System.ComponentModel.DataAnnotations;

namespace ClinicBook.Web.ViewModels
{
    public class BookAppointmentViewModel
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
        public decimal ConsultationFee { get; set; }
        public string Bio { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an appointment date")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Please select a time slot")]
        public string TimeSlot { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your reason for visit")]
        [MaxLength(250)]
        public string Reason { get; set; } = string.Empty;

        public List<string> AllSlots { get; set; } = new();
        public List<string> BookedSlots { get; set; } = new();
    }
}