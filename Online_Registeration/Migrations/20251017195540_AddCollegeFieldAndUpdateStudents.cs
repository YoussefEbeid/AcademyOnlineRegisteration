using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class AddCollegeFieldAndUpdateStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "College",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "College", "CreatedAt", "Department" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2817), "Computer Science" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "College", "CreatedAt", "Department", "Pin" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2827), "Computer Science", "1234" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "College", "CreatedAt", "Department", "Pin" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2829), "Information Systems", "1234" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "College", "CreatedAt", "Department", "Pin" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2831), "Software Engineering", "1234" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "College", "CreatedAt", "Department", "Pin" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2833), "Information Systems", "1234" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "College", "CreatedAt", "Department", "Pin" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2834), "Marine Engineering", "1234" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "College", "CreatedAt", "Department", "Pin" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2836), "Maritime Business", "1234" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "College", "CreatedAt", "Department", "Pin" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2837), "Port Management", "1234" });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "College", "CreatedAt", "CurrentCredits", "CurrentSemester", "Department", "FullName", "MaxCredits", "Pin", "RegistrationNumber", "Status" },
                values: new object[,]
                {
                    { 9, "College of Business Administration", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2839), 9, "Semester 4 - Fall 2024", "Business Administration", "Nour El-Din Ahmed", 18, "1234", "20240131", 0 },
                    { 10, "College of Business Administration", new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2841), 12, "Semester 6 - Fall 2024", "International Business", "Layla Mahmoud Said", 18, "1234", "20240132", 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "College",
                table: "Students");

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Department" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6635), "CS" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Department", "Pin" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6667), "CS", "5678" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Department", "Pin" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6670), "IT", "9012" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Department", "Pin" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6675), "CS", "3456" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Department", "Pin" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6756), "IT", "7890" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Department", "Pin" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6758), "CS", "2468" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "Department", "Pin" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6760), "IT", "1357" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "Department", "Pin" },
                values: new object[] { new DateTime(2025, 10, 17, 19, 50, 25, 937, DateTimeKind.Utc).AddTicks(6761), "CS", "9753" });
        }
    }
}
