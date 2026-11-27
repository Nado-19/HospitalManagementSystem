using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientMRN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MRN",
                table: "Patients",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            // Assign unique MRNs to existing patients
            migrationBuilder.Sql(@"
                UPDATE [Patients]
                SET [MRN] = 'MRN-' + CAST([Id] AS VARCHAR(20))
                WHERE [MRN] = '';
            ");

            // Prevent duplicate MRNs
            migrationBuilder.CreateIndex(
                name: "IX_Patients_MRN",
                table: "Patients",
                column: "MRN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_MRN",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "MRN",
                table: "Patients");
        }
    }
}