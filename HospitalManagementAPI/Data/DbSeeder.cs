
using HospitalManagementAPI.Areas.Departments.Models;
using HospitalManagementAPI.Areas.Doctors.Models;
using HospitalManagementAPI.Areas.Patients.Models;
using HospitalManagementAPI.Areas.Appointments.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Data
{
    public static class DbSeeder
    {
        // Synchronous seeding for EF Core tools
        public static void Seed(ApplicationDbContext context)
        {
            if (context.Departments.Any() ||
                context.Doctors.Any() ||
                context.Patients.Any() ||
                context.Appointments.Any())
            {
                return;
            }

            var data = CreateSeedData();

            context.Departments.AddRange(data.Departments);
            context.Doctors.AddRange(data.Doctors);
            context.Patients.AddRange(data.Patients);
            context.Appointments.AddRange(data.Appointments);

            context.SaveChanges();
        }

        // Asynchronous seeding
        public static async Task SeedAsync(
            ApplicationDbContext context,
            CancellationToken cancellationToken = default)
        {
            if (await context.Departments.AnyAsync(cancellationToken) ||
                await context.Doctors.AnyAsync(cancellationToken) ||
                await context.Patients.AnyAsync(cancellationToken) ||
                await context.Appointments.AnyAsync(cancellationToken))
            {
                return;
            }

            var data = CreateSeedData();

            context.Departments.AddRange(data.Departments);
            context.Doctors.AddRange(data.Doctors);
            context.Patients.AddRange(data.Patients);
            context.Appointments.AddRange(data.Appointments);

            await context.SaveChangesAsync(cancellationToken);
        }

        // Create all related seed records
        private static (
            List<Department> Departments,
            List<Doctor> Doctors,
            List<Patient> Patients,
            List<Appointment> Appointments)
            CreateSeedData()
        {
            var createdAt = DateTime.UtcNow;

            // =========================================
            // DEPARTMENTS
            // =========================================

            var departments = new List<Department>
            {
                new Department
                {
                    Name = "Cardiology",
                    Location = "Building A - Floor 1",
                    CreatedAt = createdAt
                },
                new Department
                {
                    Name = "Neurology",
                    Location = "Building A - Floor 2",
                    CreatedAt = createdAt
                },
                new Department
                {
                    Name = "Pediatrics",
                    Location = "Building B - Floor 1",
                    CreatedAt = createdAt
                },
                new Department
                {
                    Name = "Orthopedics",
                    Location = "Building B - Floor 2",
                    CreatedAt = createdAt
                },
                new Department
                {
                    Name = "Dermatology",
                    Location = "Building C - Floor 1",
                    CreatedAt = createdAt
                }
            };

            // =========================================
            // DOCTORS
            // =========================================

            var doctors = new List<Doctor>
            {
                new Doctor
                {
                    Name = "Dr. Ahmed Al Salem",
                    Specialization = "Cardiology",
                    Department = departments[0],
                    Email = "doctor01@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Sara Al Nasser",
                    Specialization = "Cardiology",
                    Department = departments[0],
                    Email = "doctor02@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Mohammed Al Rashid",
                    Specialization = "Neurology",
                    Department = departments[1],
                    Email = "doctor03@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Reem Al Faisal",
                    Specialization = "Neurology",
                    Department = departments[1],
                    Email = "doctor04@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Khalid Al Omar",
                    Specialization = "Pediatrics",
                    Department = departments[2],
                    Email = "doctor05@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Huda Al Mansour",
                    Specialization = "Pediatrics",
                    Department = departments[2],
                    Email = "doctor06@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Abdullah Al Hamad",
                    Specialization = "Orthopedics",
                    Department = departments[3],
                    Email = "doctor07@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Nora Al Ali",
                    Specialization = "Orthopedics",
                    Department = departments[3],
                    Email = "doctor08@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Omar Al Saud",
                    Specialization = "Dermatology",
                    Department = departments[4],
                    Email = "doctor09@example.com",
                    CreatedAt = createdAt
                },
                new Doctor
                {
                    Name = "Dr. Maha Al Hassan",
                    Specialization = "Dermatology",
                    Department = departments[4],
                    Email = "doctor10@example.com",
                    CreatedAt = createdAt
                }
            };

            // =========================================
            // PATIENTS
            // =========================================

            var patients = new List<Patient>
            {
                CreatePatient(
                    1, "Ali Al Salem", "Male",
                    new DateTime(1990, 5, 12), "O+", createdAt),

                CreatePatient(
                    2, "Fatimah Al Nasser", "Female",
                    new DateTime(1995, 8, 20), "A+", createdAt),

                CreatePatient(
                    3, "Yousef Al Rashid", "Male",
                    new DateTime(1985, 3, 15), "B+", createdAt),

                CreatePatient(
                    4, "Aisha Al Faisal", "Female",
                    new DateTime(1998, 11, 10), "AB+", createdAt),

                CreatePatient(
                    5, "Fahad Al Omar", "Male",
                    new DateTime(2018, 2, 25), "O-", createdAt),

                CreatePatient(
                    6, "Lama Al Mansour", "Female",
                    new DateTime(2020, 7, 8), "A-", createdAt),

                CreatePatient(
                    7, "Saad Al Hamad", "Male",
                    new DateTime(1975, 9, 17), "B-", createdAt),

                CreatePatient(
                    8, "Mariam Al Ali", "Female",
                    new DateTime(1988, 4, 5), "AB-", createdAt),

                CreatePatient(
                    9, "Sultan Al Saud", "Male",
                    new DateTime(2001, 6, 30), "O+", createdAt),

                CreatePatient(
                    10, "Hind Al Hassan", "Female",
                    new DateTime(1993, 12, 14), "A+", createdAt),

                CreatePatient(
                    11, "Ibrahim Al Khalid", "Male",
                    new DateTime(1982, 1, 22), "B+", createdAt),

                CreatePatient(
                    12, "Amal Al Fahad", "Female",
                    new DateTime(1997, 10, 18), "O+", createdAt),

                CreatePatient(
                    13, "Hassan Al Abdullah", "Male",
                    new DateTime(2016, 3, 9), "A+", createdAt),

                CreatePatient(
                    14, "Rana Al Mohammed", "Female",
                    new DateTime(2000, 8, 11), "AB+", createdAt),

                CreatePatient(
                    15, "Majed Al Ahmed", "Male",
                    new DateTime(1992, 6, 19), "O-", createdAt)
            };

            // =========================================
            // APPOINTMENTS
            // =========================================

            var appointments = new List<Appointment>();

            var today = DateTime.Today;

            var previousWorkingDay =
                GetWorkingDay(today.AddDays(-1), -1);

            var nextWorkingDay =
                GetWorkingDay(today.AddDays(1), 1);

            var secondWorkingDay =
                GetWorkingDay(nextWorkingDay.AddDays(1), 1);

            // 5 completed appointments
            for (int i = 0; i < 5; i++)
            {
                appointments.Add(CreateAppointment(
                    patients[i],
                    doctors[i],
                    previousWorkingDay.AddHours(9),
                    "Completed",
                    "Demo - completed consultation.",
                    createdAt));
            }

            // 2 cancelled appointments
            for (int i = 0; i < 2; i++)
            {
                appointments.Add(CreateAppointment(
                    patients[5 + i],
                    doctors[5 + i],
                    previousWorkingDay.AddHours(10),
                    "Cancelled",
                    "Demo - appointment cancelled.",
                    createdAt));
            }

            // 2 no-show appointments
            for (int i = 0; i < 2; i++)
            {
                appointments.Add(CreateAppointment(
                    patients[7 + i],
                    doctors[7 + i],
                    previousWorkingDay.AddHours(11),
                    "NoShow",
                    "Demo - patient did not attend.",
                    createdAt));
            }

            // 2 checked-in appointments
            for (int i = 0; i < 2; i++)
            {
                appointments.Add(CreateAppointment(
                    patients[9 + i],
                    doctors[i],
                    previousWorkingDay.AddHours(13),
                    "CheckedIn",
                    "Demo - patient checked in.",
                    createdAt));
            }

            // 6 upcoming booked appointments
            for (int i = 0; i < 6; i++)
            {
                appointments.Add(CreateAppointment(
                    patients[i],
                    doctors[i],
                    nextWorkingDay.AddHours(9),
                    "Booked",
                    "Demo - scheduled consultation.",
                    createdAt));
            }

            // 3 upcoming follow-up appointments
            for (int i = 0; i < 3; i++)
            {
                appointments.Add(CreateAppointment(
                    patients[11 + i],
                    doctors[6 + i],
                    secondWorkingDay.AddHours(13)
                        .AddMinutes(30),
                    "Booked",
                    "Demo - follow-up appointment.",
                    createdAt));
            }

            return (
                departments,
                doctors,
                patients,
                appointments);
        }

        // Create a patient record
        private static Patient CreatePatient(
            int number,
            string name,
            string gender,
            DateTime dateOfBirth,
            string bloodType,
            DateTime createdAt)
        {
            return new Patient
            {
                MRN = $"DEMO-{number:D4}",
                Name = name,
                Gender = gender,
                DateOfBirth = dateOfBirth,
                BloodType = bloodType,
                Phone = string.Empty,
                Address = "Riyadh",
                CreatedAt = createdAt,
                UpdatedAt = null,
                IsDeleted = false
            };
        }

        // Create an appointment with related entities
        private static Appointment CreateAppointment(
            Patient patient,
            Doctor doctor,
            DateTime appointmentDate,
            string status,
            string notes,
            DateTime createdAt)
        {
            var appointmentCreatedAt =
                appointmentDate < DateTime.Now
                    ? appointmentDate.AddDays(-1).ToUniversalTime()
                    : createdAt;

            return new Appointment
            {
                Patient = patient,
                Doctor = doctor,
                AppointmentDate = appointmentDate,
                Status = status,
                Notes = notes,
                CreatedAt = appointmentCreatedAt,
                UpdatedAt = status == "Booked"
                    ? null
                    : appointmentDate.ToUniversalTime(),
                IsDeleted = false
            };
        }

        // Find a working day, excluding Friday and Saturday
        private static DateTime GetWorkingDay(
            DateTime date,
            int direction)
        {
            while (date.DayOfWeek == DayOfWeek.Friday ||
                   date.DayOfWeek == DayOfWeek.Saturday)
            {
                date = date.AddDays(direction);
            }

            return date.Date;
        }
    }
}
