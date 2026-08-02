using HospitalSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using HospitalSystem.Models;
using System.Diagnostics;


namespace HospitalSystem.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 6;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

    public IActionResult Index(string? nameFilter,
                                   string? specializationFilter,
                                   int page = 1)
        {

            var doctors = _context.Doctors.AsQueryable();

            // Search by doctor name
            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                doctors = doctors.Where(d =>
                    d.Name.Contains(nameFilter));
            }

            // Filter by specialization
            if (!string.IsNullOrWhiteSpace(specializationFilter))
            {
                doctors = doctors.Where(d =>
                    d.Specialization == specializationFilter);
            }

            int totalDoctors = doctors.Count();

            var doctorList = doctors
                .OrderBy(d => d.Name)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            ViewBag.NameFilter = nameFilter;
            ViewBag.SpecializationFilter = specializationFilter;

            ViewBag.Specializations = _context.Doctors
                .Select(d => d.Specialization)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalDoctors / PageSize);

            return View(doctorList);
        }
    }
}
