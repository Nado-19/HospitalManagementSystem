using HospitalManagementAPI.Areas.Departments.Models;
using HospitalManagementAPI.Areas.Doctors.Models;
using HospitalManagementAPI.Areas.Patients.Models;
using HospitalManagementAPI.Areas.Appointments.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Departments Table
        public DbSet<Department> Departments { get; set; }

        // Doctors Table
        public DbSet<Doctor> Doctors { get; set; }

        // Patients Table
        public DbSet<Patient> Patients { get; set; }

        // Appointments Table
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Patient MRN must be unique
            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.MRN)
                .IsUnique();

            // Appointment -> Patient
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> Doctor
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}