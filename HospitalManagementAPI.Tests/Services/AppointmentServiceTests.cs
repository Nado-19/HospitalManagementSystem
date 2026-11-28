using HospitalManagementAPI.Areas.Departments.Models;
using HospitalManagementAPI.Areas.Doctors.Models;
using HospitalManagementAPI.Areas.Patients.Models;
using HospitalManagementAPI.DTOs.Appointments;
using HospitalManagementAPI.Services.Implementations;
using HospitalManagementAPI.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Tests.Services
{
    public class AppointmentServiceTests
    {
        // Generate a future working day
        private static DateTime GetNextWorkingDay()
        {
            var date = DateTime.Today.AddDays(1);

            while (date.DayOfWeek == DayOfWeek.Friday ||
                   date.DayOfWeek == DayOfWeek.Saturday)
            {
                date = date.AddDays(1);
            }

            return date;
        }

        // Generate a future weekend date
        private static DateTime GetNextFriday()
        {
            var date = DateTime.Today.AddDays(1);

            while (date.DayOfWeek != DayOfWeek.Friday)
            {
                date = date.AddDays(1);
            }

            return date;
        }

        // Create test department, doctor and patient
        private static async Task<CreateAppointmentDto>
            CreateTestDataAsync(
                TestDatabase database,
                DateTime appointmentDate)
        {
            var context = database.Context;

            var department = new Department
            {
                Name = "Test Department",
                Location = "Test Building",
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var doctor = new Doctor
            {
                Name = "Test Doctor",
                Specialization = "Cardiology",
                Department = department,
                Phone = string.Empty,
                Email = "doctor@example.com",
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var patient = new Patient
            {
                MRN = "TEST-001",
                Name = "Test Patient",
                Gender = "Male",
                DateOfBirth = new DateTime(1995, 1, 1),
                Phone = string.Empty,
                Address = string.Empty,
                BloodType = "O+",
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            context.Departments.Add(department);
            context.Doctors.Add(doctor);
            context.Patients.Add(patient);

            await context.SaveChangesAsync();

            return new CreateAppointmentDto
            {
                DoctorId = doctor.Id,
                PatientId = patient.Id,
                AppointmentDate = appointmentDate,
                Status = "Booked",
                Notes = "Test appointment"
            };
        }

        // TEST 1: Valid appointment
        [Fact]
        public async Task CreateAsync_ValidAppointment_ShouldSucceed()
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                GetNextWorkingDay().AddHours(9));

            var result = await service.CreateAsync(dto);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("Booked", result.Status);
            Assert.Equal(dto.DoctorId, result.DoctorId);
            Assert.Equal(dto.PatientId, result.PatientId);
            Assert.Equal(dto.AppointmentDate, result.AppointmentDate);

            Assert.Equal(
                1,
                await database.Context.Appointments.CountAsync());
        }

        // TEST 2: Prevent double booking
        [Fact]
        public async Task CreateAsync_DoubleBooking_ShouldThrowException()
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                GetNextWorkingDay().AddHours(9));

            await service.CreateAsync(dto);

            var exception =
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => service.CreateAsync(dto));

            Assert.Contains(
                "already has an appointment",
                exception.Message);

            Assert.Equal(
                1,
                await database.Context.Appointments.CountAsync());
        }

        // TEST 3: Prevent past appointments
        [Fact]
        public async Task CreateAsync_PastAppointment_ShouldThrowException()
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                DateTime.Today.AddDays(-1).AddHours(9));

            var exception =
                await Assert.ThrowsAsync<ArgumentException>(
                    () => service.CreateAsync(dto));

            Assert.Contains("past", exception.Message);

            Assert.Equal(
                0,
                await database.Context.Appointments.CountAsync());
        }

        // TEST 4: Prevent appointments outside working hours
        [Theory]
        [InlineData(7)]
        [InlineData(15)]
        [InlineData(16)]
        public async Task CreateAsync_OutsideWorkingHours_ShouldThrowException(
            int hour)
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                GetNextWorkingDay().AddHours(hour));

            var exception =
                await Assert.ThrowsAsync<ArgumentException>(
                    () => service.CreateAsync(dto));

            Assert.Contains(
                "08:00 and 15:00",
                exception.Message);
        }

        // TEST 5: Prevent weekend appointments
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public async Task CreateAsync_Weekend_ShouldThrowException(
            int daysAfterFriday)
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                GetNextFriday()
                    .AddDays(daysAfterFriday)
                    .AddHours(9));

            var exception =
                await Assert.ThrowsAsync<ArgumentException>(
                    () => service.CreateAsync(dto));

            Assert.Contains(
                "Sunday to Thursday",
                exception.Message);
        }

        // TEST 6: Validate 30-minute appointment slots
        [Theory]
        [InlineData(10)]
        [InlineData(15)]
        [InlineData(45)]
        public async Task CreateAsync_InvalidTimeSlot_ShouldThrowException(
            int minute)
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                GetNextWorkingDay()
                    .AddHours(9)
                    .AddMinutes(minute));

            var exception =
                await Assert.ThrowsAsync<ArgumentException>(
                    () => service.CreateAsync(dto));

            Assert.Contains(
                "30-minute slot",
                exception.Message);
        }

        // TEST 7: Valid status transitions
        [Fact]
        public async Task UpdateStatusAsync_ValidTransition_ShouldSucceed()
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                GetNextWorkingDay().AddHours(9));

            var appointment = await service.CreateAsync(dto);

            var checkedIn = await service.UpdateStatusAsync(
                appointment.Id,
                new UpdateAppointmentStatusDto
                {
                    Status = "CheckedIn"
                });

            Assert.NotNull(checkedIn);
            Assert.Equal("CheckedIn", checkedIn.Status);

            var completed = await service.UpdateStatusAsync(
                appointment.Id,
                new UpdateAppointmentStatusDto
                {
                    Status = "Completed"
                });

            Assert.NotNull(completed);
            Assert.Equal("Completed", completed.Status);

            var savedAppointment =
                await database.Context.Appointments
                    .AsNoTracking()
                    .SingleAsync();

            Assert.Equal("Completed", savedAppointment.Status);
        }

        // TEST 8: Invalid status transition
        [Fact]
        public async Task UpdateStatusAsync_InvalidTransition_ShouldThrowException()
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new AppointmentService(database.Context);

            var dto = await CreateTestDataAsync(
                database,
                GetNextWorkingDay().AddHours(9));

            var appointment = await service.CreateAsync(dto);

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.UpdateStatusAsync(
                    appointment.Id,
                    new UpdateAppointmentStatusDto
                    {
                        Status = "Completed"
                    }));

            var savedAppointment =
                await database.Context.Appointments
                    .AsNoTracking()
                    .SingleAsync();

            Assert.Equal("Booked", savedAppointment.Status);
        }
    }
}