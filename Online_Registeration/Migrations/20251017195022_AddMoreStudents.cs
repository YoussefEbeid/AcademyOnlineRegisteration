using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7485));

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "CreatedAt", "CurrentCredits", "CurrentSemester", "Department", "FullName", "MaxCredits", "Pin", "RegistrationNumber", "Status" },
                values: new object[,]
                {
                    { 2, new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7507), 0, "Semester 6 - Fall 2024", "CS", "Ahmed Mohamed Al-Attar", 18, "5678", "20240124", 0 },
                    { 3, new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7509), 6, "Semester 4 - Fall 2024", "IT", "Sara Hassan Mohamed", 18, "9012", "20240125", 0 },
                    { 4, new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7512), 12, "Semester 8 - Fall 2024", "CS", "Omar Ali Ibrahim", 18, "3456", "20240126", 0 },
                    { 5, new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7514), 9, "Semester 2 - Fall 2024", "IT", "Fatima Ahmed Salem", 18, "7890", "20240127", 0 },
                    { 6, new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7516), 3, "Semester 6 - Fall 2024", "CS", "Youssef Mahmoud Hassan", 18, "2468", "20240128", 0 },
                    { 7, new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7518), 15, "Semester 4 - Fall 2024", "IT", "Mariam Khaled Ali", 18, "1357", "20240129", 0 },
                    { 8, new DateTime(2025, 10, 17, 19, 50, 22, 194, DateTimeKind.Utc).AddTicks(7520), 6, "Semester 8 - Fall 2024", "CS", "Hassan Mohamed Farouk", 18, "9753", "20240130", 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 18, 3, 15, 664, DateTimeKind.Utc).AddTicks(7930));
        }
    }
}
