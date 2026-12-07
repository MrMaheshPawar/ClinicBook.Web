using ClinicBook.Web.Models;

namespace ClinicBook.Web.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalAppointments { get; set; }
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int CompletedCount { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalPatients { get; set; }
        public string? StatusFilter { get; set; }

        public List<Appointment> Appointments { get; set; } = new();
        public List<Doctor> Doctors { get; set; } = new();
    }
}