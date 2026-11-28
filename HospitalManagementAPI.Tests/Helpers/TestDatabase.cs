using HospitalManagementAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Tests.Helpers
{
    public sealed class TestDatabase : IAsyncDisposable
    {
        public ApplicationDbContext Context { get; }

        private TestDatabase(ApplicationDbContext context)
        {
            Context = context;
        }

        public static async Task<TestDatabase> CreateAsync()
        {
            var databaseName =
                $"HospitalManagementTests_{Guid.NewGuid():N}";

            var connectionString =
                $@"Server=localhost\SQLEXPRESS;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;";

            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

            var context = new ApplicationDbContext(options);

            try
            {
                await context.Database.EnsureCreatedAsync();

                return new TestDatabase(context);
            }
            catch
            {
                await context.DisposeAsync();
                throw;
            }
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await Context.Database.EnsureDeletedAsync();
            }
            finally
            {
                await Context.DisposeAsync();
            }
        }
    }
}