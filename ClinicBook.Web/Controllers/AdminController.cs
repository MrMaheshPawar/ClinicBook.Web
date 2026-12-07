using ClinicBook.Web.Data;
using ClinicBook.Web.Models;
using ClinicBook.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicBook.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(string? status)
        {
            var allAppointments = await _db.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenBy(a => a.TimeSlot)
                .ToListAsync();

            var filteredAppointments = string.IsNullOrWhiteSpace(status)
                ? allAppointments
                : allAppointments.Where(a => a.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();

            var doctors = await _db.Doctors
                .OrderBy(d => d.FullName)
                .ToListAsync();

            var vm = new AdminDashboardViewModel
            {
                TotalAppointments = allAppointments.Count,
                PendingCount = allAppointments.Count(a => a.Status == "Pending"),
                ApprovedCount = allAppointments.Count(a => a.Status == "Approved"),
                CompletedCount = allAppointments.Count(a => a.Status == "Completed"),
                TotalDoctors = doctors.Count,
                TotalPatients = await _db.Users.CountAsync(u => u.Role == "Patient"),
                StatusFilter = status,
                Appointments = filteredAppointments,
                Doctors = doctors
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var allowed = new[] { "Approved", "Completed", "Cancelled" };
            if (!allowed.Contains(status))
            {
                TempData["Error"] = "Invalid status update requested.";
                return RedirectToAction(nameof(Dashboard));
            }

            var appointment = await _db.Appointments.FindAsync(id);
            if (appointment == null)
            {
                TempData["Error"] = "Appointment not found.";
                return RedirectToAction(nameof(Dashboard));
            }

            appointment.Status = status;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Appointment #{appointment.Id} updated to {status}.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDoctor(AddDoctorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please provide valid details for the new doctor.";
                return RedirectToAction(nameof(Dashboard));
            }

            var doctor = new Doctor
            {
                FullName = model.FullName.Trim(),
                Specialization = model.Specialization.Trim(),
                ExperienceYears = model.ExperienceYears,
                ConsultationFee = model.ConsultationFee,
                Bio = string.IsNullOrWhiteSpace(model.Bio)
                    ? $"Experienced {model.Specialization.Trim()} specialist."
                    : model.Bio.Trim(),
                IsAvailable = true
            };

            _db.Doctors.Add(doctor);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{doctor.FullName} added to clinic directory.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            var doctor = await _db.Doctors.FindAsync(id);
            if (doctor == null)
            {
                TempData["Error"] = "Doctor not found.";
                return RedirectToAction(nameof(Dashboard));
            }

            doctor.IsAvailable = !doctor.IsAvailable;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{doctor.FullName} marked as {(doctor.IsAvailable ? "Available" : "Unavailable")}.";
            return RedirectToAction(nameof(Dashboard));
        }
    }
}