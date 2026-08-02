using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }


            // Show booking form
            public IActionResult Book(int id)
            {
                var doctor = _context.Doctors.FirstOrDefault(d => d.Id == id);

                if (doctor == null)
                {
                    return NotFound();
                }

                ViewBag.Doctor = doctor;

                Appointment appointment = new Appointment();
                appointment.Doctorid = id;

                return View(appointment);
            }

        // Save appointment
        [HttpPost]
        public IActionResult Book(Appointment appointment)
        {
            appointment.Id = 0;

            _context.Appointments.Add(appointment);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // View appointments
        public IActionResult Index()
            {
                var appointments = _context.Appointments
                    .Include(a => a.doctor)
                    .ToList();

                return View(appointments);
            }
        }
    
}
