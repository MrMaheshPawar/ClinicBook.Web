using ClinicBook.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicBook.Web.Data
{
    public static class DbInitializer
    {
        public static void Seed(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();

            if (!db.Users.Any())
            {
                var hasher = new PasswordHasher<User>();

                var admin = new User
                {
                    FullName = "Clinic Admin",
                    Email = "admin@clinicbook.com",
                    Phone = "9876543210",
                    Role = "Admin"
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

                var patient = new User
                {
                    FullName = "Mahesh Pawar",
                    Email = "mahesh@clinicbook.com",
                    Phone = "9370075880",
                    Role = "Patient"
                };
                patient.PasswordHash = hasher.HashPassword(patient, "Patient@123");

                db.Users.AddRange(admin, patient);
                db.SaveChanges();
            }

            if (!db.Doctors.Any())
            {
                db.Doctors.AddRange(
                    new Doctor
                    {
                        FullName = "Dr. Priya Deshmukh",
                        Specialization = "Cardiology",
                        ExperienceYears = 12,
                        ConsultationFee = 800,
                        Bio = "Interventional cardiologist specializing in preventive heart care and ECG evaluation.",
                        IsAvailable = true
                    },
                    new Doctor
                    {
                        FullName = "Dr. Arjun Kulkarni",
                        Specialization = "Dermatology",
                        ExperienceYears = 8,
                        ConsultationFee = 600,
                        Bio = "Clinical dermatologist focused on skin allergies, acne management, and hair disorders.",
                        IsAvailable = true
                    },
                    new Doctor
                    {
                        FullName = "Dr. Sneha Joshi",
                        Specialization = "Pediatrics",
                        ExperienceYears = 10,
                        ConsultationFee = 500,
                        Bio = "Child health specialist covering routine vaccinations, nutrition, and newborn care.",
                        IsAvailable = true
                    },
                    new Doctor
                    {
                        FullName = "Dr. Vikram Patil",
                        Specialization = "Orthopedics",
                        ExperienceYears = 15,
                        ConsultationFee = 750,
                        Bio = "Joint replacement and sports injury specialist treating spine and knee conditions.",
                        IsAvailable = true
                    },
                    new Doctor
                    {
                        FullName = "Dr. Ananya Rao",
                        Specialization = "Neurology",
                        ExperienceYears = 11,
                        ConsultationFee = 900,
                        Bio = "Neurologist handling migraine management, nerve disorders, and stroke rehabilitation.",
                        IsAvailable = true
                    },
                    new Doctor
                    {
                        FullName = "Dr. Rohan Mehta",
                        Specialization = "General Medicine",
                        ExperienceYears = 7,
                        ConsultationFee = 400,
                        Bio = "Primary care physician for fever, diabetes monitoring, hypertension, and annual checkups.",
                        IsAvailable = true
                    }
                );
                db.SaveChanges();
            }

            if (!db.Appointments.Any())
            {
                var patient = db.Users.First(u => u.Role == "Patient");
                var cardio = db.Doctors.First(d => d.Specialization == "Cardiology");
                var derma = db.Doctors.First(d => d.Specialization == "Dermatology");

                db.Appointments.AddRange(
                    new Appointment
                    {
                        PatientId = patient.Id,
                        DoctorId = cardio.Id,
                        AppointmentDate = DateTime.Today.AddDays(1),
                        TimeSlot = "10:00 AM",
                        Reason = "Routine heart checkup and blood pressure review",
                        Status = "Pending"
                    },
                    new Appointment
                    {
                        PatientId = patient.Id,
                        DoctorId = derma.Id,
                        AppointmentDate = DateTime.Today.AddDays(2),
                        TimeSlot = "11:00 AM",
                        Reason = "Seasonal skin allergy consultation",
                        Status = "Approved"
                    }
                );
                db.SaveChanges();
            }
        }
    }
}