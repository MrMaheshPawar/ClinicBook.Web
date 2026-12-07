using System.Diagnostics;
using ClinicBook.Web.Data;
using ClinicBook.Web.Models;
using ClinicBook.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicBook.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? search, string? specialization)
        {
            var query = _db.Doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(d =>
                    d.FullName.ToLower().Contains(term) ||
                    d.Specialization.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(specialization))
            {
                query = query.Where(d => d.Specialization == specialization);
            }

            var doctors = await query
                .OrderByDescending(d => d.IsAvailable)
                .ThenBy(d => d.FullName)
                .ToListAsync();

            var specializations = await _db.Doctors
                .Select(d => d.Specialization)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            var vm = new HomeIndexViewModel
            {
                Doctors = doctors,
                Specializations = specializations,
                SearchTerm = search,
                SelectedSpecialization = specialization,
                TotalDoctors = await _db.Doctors.CountAsync(),
                AvailableDoctors = await _db.Doctors.CountAsync(d => d.IsAvailable)
            };

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}