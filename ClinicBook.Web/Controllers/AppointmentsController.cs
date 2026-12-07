using System.Security.Claims;
using ClinicBook.Web.Data;
using ClinicBook.Web.Models;
using ClinicBook.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicBook.Web.Controllers
{
    [Authorize(Roles = "Patient")]
    public class AppointmentsController : Controller
    {
        private readonly AppDbContext _db;

        private static readonly List<string> StandardSlots = new()
        {
            "09:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM",
            "02:00 PM", "02:30 PM", "03:00 PM", "04:00 PM", "05:00 PM"
        };

        public AppointmentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> MyAppointments()
        {
            var patientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var appointments = await _db.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenBy(a => a.TimeSlot)
                .ToListAsync();

            return View(appointments);
        }

        [HttpGet]
        public async Task<IActionResult> Book(int doctorId)
        {
            var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.Id == doctorId && d.IsAvailable);
            if (doctor == null)
            {
                TempData["Error"] = "Selected doctor is currently unavailable.";
                return RedirectToAction("Index", "Home");
            }

            var defaultDate = DateTime.Today.AddDays(1);
            var bookedSlots = await GetBookedSlotsForDateAsync(doctor.Id, defaultDate);

            var vm = new BookAppointmentViewModel
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.FullName,
                Specialization = doctor.Specialization,
                ExperienceYears = doctor.ExperienceYears,
                ConsultationFee = doctor.ConsultationFee,
                Bio = doctor.Bio,
                AppointmentDate = defaultDate,
                AllSlots = StandardSlots,
                BookedSlots = bookedSlots
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetBookedSlots(int doctorId, DateTime date)
        {
            var booked = await GetBookedSlotsForDateAsync(doctorId, date);
            return Json(booked);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(BookAppointmentViewModel model)
        {
            var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.Id == model.DoctorId && d.IsAvailable);
            if (doctor == null)
            {
                TempData["Error"] = "Selected doctor is currently unavailable.";
                return RedirectToAction("Index", "Home");
            }

            if (model.AppointmentDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("AppointmentDate", "Appointment date cannot be in the past.");
            }

            if (!StandardSlots.Contains(model.TimeSlot))
            {
                ModelState.AddModelError("TimeSlot", "Please select a valid time slot.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateBookingViewModelAsync(model, doctor);
                return View(model);
            }

            var alreadyBooked = await _db.Appointments.AnyAsync(a =>
                a.DoctorId == doctor.Id &&
                a.AppointmentDate.Date == model.AppointmentDate.Date &&
                a.TimeSlot == model.TimeSlot &&
                a.Status != "Cancelled");

            if (alreadyBooked)
            {
                ModelState.AddModelError("TimeSlot", "This time slot was just booked. Please select another slot.");
                await PopulateBookingViewModelAsync(model, doctor);
                return View(model);
            }

            var patientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctor.Id,
                AppointmentDate = model.AppointmentDate.Date,
                TimeSlot = model.TimeSlot,
                Reason = model.Reason.Trim(),
                Status = "Pending"
            };

            try
            {
                _db.Appointments.Add(appointment);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("TimeSlot", "This time slot is no longer available. Please choose another.");
                await PopulateBookingViewModelAsync(model, doctor);
                return View(model);
            }

            TempData["Success"] = $"Appointment booked with {doctor.FullName} on {model.AppointmentDate:dd MMM yyyy} at {model.TimeSlot}.";
            return RedirectToAction(nameof(MyAppointments));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var patientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var appointment = await _db.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.PatientId == patientId);

            if (appointment == null)
            {
                TempData["Error"] = "Appointment not found.";
                return RedirectToAction(nameof(MyAppointments));
            }

            if (appointment.Status != "Pending" && appointment.Status != "Approved")
            {
                TempData["Error"] = "Only pending or approved appointments can be cancelled.";
                return RedirectToAction(nameof(MyAppointments));
            }

            appointment.Status = "Cancelled";
            await _db.SaveChangesAsync();

            TempData["Success"] = "Appointment cancelled and time slot released.";
            return RedirectToAction(nameof(MyAppointments));
        }

        private async Task<List<string>> GetBookedSlotsForDateAsync(int doctorId, DateTime date)
        {
            return await _db.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date && a.Status != "Cancelled")
                .Select(a => a.TimeSlot)
                .ToListAsync();
        }

        private async Task PopulateBookingViewModelAsync(BookAppointmentViewModel model, Doctor doctor)
        {
            model.DoctorName = doctor.FullName;
            model.Specialization = doctor.Specialization;
            model.ExperienceYears = doctor.ExperienceYears;
            model.ConsultationFee = doctor.ConsultationFee;
            model.Bio = doctor.Bio;
            model.AllSlots = StandardSlots;
            model.BookedSlots = await GetBookedSlotsForDateAsync(doctor.Id, model.AppointmentDate);
        }
    }
}