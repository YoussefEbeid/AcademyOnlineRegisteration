using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStudentsForFall2025 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8081), "Semester 1 - Fall 2025", "Mechanical Engineering", "2500123" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8097), "Semester 9 - Fall 2025", "Electrical Engineering", "2100124" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8100), "Semester 7 - Fall 2025", "Civil Engineering", "2200125" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8101), "Semester 5 - Fall 2025", "Chemical Engineering", "2300126" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8103), "Semester 3 - Fall 2025", "Marine Engineering", "2400127" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Computing & Information Technology", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8105), "Semester 9 - Fall 2025", "Computer Science", "2100128" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Computing & Information Technology", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8107), "Semester 7 - Fall 2025", "Information Systems", "2200129" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Computing & Information Technology", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8108), "Semester 1 - Fall 2025", "Software Engineering", "2500130" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8110), "Semester 5 - Fall 2025", "2300131" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8112), "Semester 9 - Fall 2025", "2100132" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8114), "Semester 7 - Fall 2025", "Mechanical Engineering", "2200133" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Computing & Information Technology", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8116), "Semester 5 - Fall 2025", "Computer Science", "2300134" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { "College of Computing & Information Technology", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8157), "Semester 9 - Fall 2025", "2100135" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8159), "Semester 3 - Fall 2025", "2400136" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8161), "Graduated - Spring 2025", "Mechanical Engineering", "Mahmoud Hassan Ali", "1900137" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "College of Computing & Information Technology", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8163), "Graduated - Spring 2025", "Computer Science", "Fatima Mohamed Ibrahim", "2000138" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8165), "Graduated - Spring 2024", "Electrical Engineering", "Youssef Khalil Said", "1900139" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "CurrentSemester", "FullName", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8167), "Graduated - Spring 2024", "Mariam Ahmed Farouk", "2100140" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "College of Computing & Information Technology", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8168), "Graduated - Fall 2023", "Information Systems", "Hassan Omar Mohamed", "2200141" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "Faculty of Engineering", new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8170), "Graduated - Fall 2023", "Civil Engineering", "Nour El-Din Mahmoud", "1900142" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7432), "Semester 8 - Fall 2024", "Computer Science", "20240123" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7442), "Semester 6 - Fall 2024", "Computer Science", "20240124" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7445), "Semester 4 - Fall 2024", "Information Systems", "20240125" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7447), "Semester 8 - Fall 2024", "Software Engineering", "20240126" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7448), "Semester 2 - Fall 2024", "Information Systems", "20240127" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7450), "Semester 6 - Fall 2024", "Marine Engineering", "20240128" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7453), "Semester 4 - Fall 2024", "Maritime Business", "20240129" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7455), "Semester 8 - Fall 2024", "Port Management", "20240130" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7457), "Semester 4 - Fall 2024", "20240131" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7458), "Semester 6 - Fall 2024", "20240132" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7460), "Semester 4 - Fall 2024", "Computer Science", "8820133" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "RegistrationNumber" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7461), "Semester 6 - Fall 2024", "Maritime Business", "8820134" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7463), "Semester 2 - Fall 2024", "9920135" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "CurrentSemester", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7464), "Semester 4 - Fall 2024", "9920136" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7466), "Graduated - Spring 2024", "Computer Science", "Dr. Mahmoud Hassan Ali", "2120137" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7468), "Graduated - Spring 2024", "Marine Engineering", "Dr. Fatima Mohamed Ibrahim", "2220138" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7469), "Graduated - Spring 2023", "Information Systems", "Eng. Youssef Khalil Said", "2320139" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "CurrentSemester", "FullName", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7471), "Graduated - Spring 2023", "Eng. Mariam Ahmed Farouk", "2420140" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "College of Maritime Transport", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7472), "Graduated - Fall 2022", "Port Management", "Eng. Hassan Omar Mohamed", "2520141" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "College", "CreatedAt", "CurrentSemester", "Department", "FullName", "RegistrationNumber" },
                values: new object[] { "College of Engineering and Technology", new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7473), "Graduated - Fall 2022", "Software Engineering", "Dr. Nour El-Din Mahmoud", "2120142" });
        }
    }
}
