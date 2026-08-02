using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;

namespace HospitalSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr. ahmed hamza", Specialization = "Cardiology", ImageUrl = "/images/doctor1.jpg" },
                new Doctor { Id = 2, Name = "Dr. Michael Chen", Specialization = "Neurology", ImageUrl = "/images/doctor2.jpg" },
                new Doctor { Id = 3, Name = "Dr. Emily Davis", Specialization = "Pediatrics", ImageUrl = "/images/doctor4.jpg" },
                new Doctor { Id = 4, Name = "Dr. James Wilson", Specialization = "Orthopedics", ImageUrl = "/images/doctor5.jpg" },
                new Doctor { Id = 5, Name = "Dr. Olivia Martinez", Specialization = "Dermatology", ImageUrl = "/images/doctor6.jpg" },
                new Doctor { Id = 6, Name = "Dr. David Lee", Specialization = "Cardiology", ImageUrl = "/images/doctor1.jpg" },
                new Doctor { Id = 7, Name = "Dr. Sophia Brown", Specialization = "Gynecology", ImageUrl = "/images/doctor2.jpg" }

            );
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    optionsBuilder.UseSqlServer("Data Source =.,Initial Catalog = hospitalated Security = True; Connect Timeout = 30; Encrypt = True; Trust Server Certificate = False");
        //}
    }
}
