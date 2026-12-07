using ClinicBook.Web.Models;

namespace ClinicBook.Web.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<Doctor> Doctors { get; set; } = new();
        public List<string> Specializations { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? SelectedSpecialization { get; set; }
        public int TotalDoctors { get; set; }
        public int AvailableDoctors { get; set; }
    }
}