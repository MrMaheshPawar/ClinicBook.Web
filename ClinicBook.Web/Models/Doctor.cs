using System.ComponentModel.DataAnnotations;

namespace ClinicBook.Web.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(80)]
        public string Specialization { get; set; } = string.Empty;

        [Range(0, 60)]
        public int ExperienceYears { get; set; }

        [Range(0, 50000)]
        public decimal ConsultationFee { get; set; }

        [MaxLength(300)]
        public string Bio { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}