using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6207));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6226));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6229));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6230));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6238));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6240));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6241));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6243));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6246));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6247));

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "College", "CreatedAt", "CurrentCredits", "CurrentSemester", "Department", "FullName", "MaxCredits", "Pin", "RegistrationNumber", "Status" },
                values: new object[,]
                {
                    { 11, "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6249), 6, "Semester 4 - Fall 2024", "Computer Science", "Mohamed Ali Hassan", 18, "1234", "8820133", 1 },
                    { 12, "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6251), 9, "Semester 6 - Fall 2024", "Maritime Business", "Aisha Khalil Omar", 18, "1234", "8820134", 1 },
                    { 13, "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6254), 3, "Semester 2 - Fall 2024", "Software Engineering", "Khalid Youssef Mohamed", 18, "1234", "9920135", 3 },
                    { 14, "College of Business Administration", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6255), 6, "Semester 4 - Fall 2024", "Business Administration", "Hala Ahmed Salem", 18, "1234", "9920136", 3 },
                    { 15, "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6259), 0, "Graduated - Spring 2024", "Computer Science", "Dr. Mahmoud Hassan Ali", 18, "1234", "1920137", 2 },
                    { 16, "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6261), 0, "Graduated - Spring 2024", "Marine Engineering", "Dr. Fatima Mohamed Ibrahim", 18, "1234", "1920138", 2 },
                    { 17, "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6263), 0, "Graduated - Spring 2023", "Information Systems", "Eng. Youssef Khalil Said", 18, "1234", "1920139", 2 },
                    { 18, "College of Business Administration", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6264), 0, "Graduated - Spring 2023", "International Business", "Eng. Mariam Ahmed Farouk", 18, "1234", "1920140", 2 },
                    { 19, "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6265), 0, "Graduated - Fall 2022", "Port Management", "Eng. Hassan Omar Mohamed", 18, "1234", "1920141", 2 },
                    { 20, "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6267), 0, "Graduated - Fall 2022", "Software Engineering", "Dr. Nour El-Din Mahmoud", 18, "1234", "1920142", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2817));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2827));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2829));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2831));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2833));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2834));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2836));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2837));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2839));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 19, 55, 40, 329, DateTimeKind.Utc).AddTicks(2841));
        }
    }
}
