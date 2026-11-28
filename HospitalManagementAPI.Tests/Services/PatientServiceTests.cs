using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Patients;
using HospitalManagementAPI.Services.Implementations;
using HospitalManagementAPI.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Tests.Services
{
    public class PatientServiceTests
    {
        private static CreatePatientDto CreateValidPatient(
            string mrn = "TEST-001")
        {
            return new CreatePatientDto
            {
                MRN = mrn,
                Name = "Test Patient",
                Gender = "Male",
                DateOfBirth = new DateTime(1995, 1, 1),
                Phone = string.Empty,
                Address = string.Empty,
                BloodType = "O+"
            };
        }

        // TEST 1: Valid patient
        [Fact]
        public async Task CreateAsync_ValidPatient_ShouldSucceed()
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new PatientService(database.Context);

            var dto = CreateValidPatient();

            var result = await service.CreateAsync(dto);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal(dto.MRN, result.MRN);
            Assert.Equal(dto.Name, result.Name);
            Assert.Equal(dto.DateOfBirth, result.DateOfBirth);

            Assert.Equal(
                1,
                await database.Context.Patients.CountAsync());
        }

        // TEST 2: Prevent duplicate MRN
        [Fact]
        public async Task CreateAsync_DuplicateMRN_ShouldThrowException()
        {
            await using var database =
                await TestDatabase.CreateAsync();

            var service =
                new PatientService(database.Context);

            var firstPatient =
                CreateValidPatient("TEST-001");

            await service.CreateAsync(firstPatient);

            var secondPatient =
                CreateValidPatient(" test-001 ");

            secondPatient.Name = "Another Test Patient";

            var exception =
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => service.CreateAsync(secondPatient));

            Assert.Contains(
                "MRN already exists",
                exception.Message);

            Assert.Equal(
                1,
                await database.Context.Patients.CountAsync());
        }

        // TEST 3: Prevent future date of birth
        [Fact]
        public async Task CreateAsync_FutureDateOfBirth_ShouldThrowException()
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

            await using var context =
                new ApplicationDbContext(options);

            var service = new PatientService(context);

            var dto = CreateValidPatient();

            dto.DateOfBirth =
                DateTime.UtcNow.Date.AddDays(1);

            var exception =
                await Assert.ThrowsAsync<ArgumentException>(
                    () => service.CreateAsync(dto));

            Assert.Contains(
                "Date of birth cannot be in the future",
                exception.Message);
        }

        // TEST 4: MRN is required
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateAsync_MissingMRN_ShouldThrowException(
            string mrn)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

            await using var context =
                new ApplicationDbContext(options);

            var service = new PatientService(context);

            var dto = CreateValidPatient(mrn);

            var exception =
                await Assert.ThrowsAsync<ArgumentException>(
                    () => service.CreateAsync(dto));

            Assert.Contains(
                "MRN is required",
                exception.Message);
        }
    }
}