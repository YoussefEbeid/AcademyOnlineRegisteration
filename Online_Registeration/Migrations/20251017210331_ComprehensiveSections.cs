using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class ComprehensiveSections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 3, "Wednesday", "Wednesday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 4, "Thursday", "Thursday 14:00-16:00" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 5, "Sunday", "Sunday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 6, "Monday", "Monday 14:00-16:00" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 63, "Tuesday", "Tuesday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 64, "Wednesday", "Wednesday 14:00-16:00" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 65, "Thursday", "Thursday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CourseId", "Day", "Instructor", "Schedule", "TimeSlot" },
                values: new object[] { 7, "Sunday", "Dr. Ahmed Hassan", "Sunday 10:00-11:30", "10:00-11:30" });

            migrationBuilder.InsertData(
                table: "Sections",
                columns: new[] { "Id", "Capacity", "CourseId", "Day", "EnrolledCount", "Group", "Instructor", "Room", "Schedule", "SectionNumber", "SectionType", "TimeSlot" },
                values: new object[,]
                {
                    { 11, 25, 8, "Monday", 0, "A", "Dr. Fatima Ali", "Lab 205", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 12, 30, 9, "Tuesday", 0, "A", "Dr. Omar Khalil", "Hall 107", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 13, 25, 10, "Wednesday", 0, "A", "Dr. Mariam Said", "Lab 206", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 14, 30, 11, "Thursday", 0, "A", "Dr. Youssef Mahmoud", "Hall 108", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 15, 25, 12, "Sunday", 0, "A", "Dr. Layla Ibrahim", "Lab 207", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 16, 30, 66, "Monday", 0, "A", "Dr. Hassan Mohamed", "Hall 109", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 17, 25, 67, "Tuesday", 0, "A", "Dr. Nour Ahmed", "Lab 208", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 18, 30, 68, "Wednesday", 0, "A", "Dr. Khalid Salem", "Hall 110", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 19, 30, 13, "Thursday", 0, "A", "Dr. Ahmed Hassan", "Hall 111", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 20, 25, 14, "Sunday", 0, "A", "Dr. Fatima Ali", "Lab 209", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 21, 30, 15, "Monday", 0, "A", "Dr. Omar Khalil", "Hall 112", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 22, 25, 16, "Tuesday", 0, "A", "Dr. Mariam Said", "Lab 210", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 23, 30, 17, "Wednesday", 0, "A", "Dr. Youssef Mahmoud", "Hall 113", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 24, 25, 18, "Thursday", 0, "A", "Dr. Layla Ibrahim", "Lab 211", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 25, 30, 69, "Sunday", 0, "A", "Dr. Hassan Mohamed", "Hall 114", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 26, 25, 70, "Monday", 0, "A", "Dr. Nour Ahmed", "Lab 212", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 27, 30, 71, "Tuesday", 0, "A", "Dr. Khalid Salem", "Hall 115", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 28, 30, 19, "Wednesday", 0, "A", "Dr. Ahmed Hassan", "Hall 116", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 29, 25, 20, "Thursday", 0, "A", "Dr. Fatima Ali", "Lab 213", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 30, 30, 21, "Sunday", 0, "A", "Dr. Omar Khalil", "Hall 117", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 31, 25, 22, "Monday", 0, "A", "Dr. Mariam Said", "Lab 214", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 32, 30, 23, "Tuesday", 0, "A", "Dr. Youssef Mahmoud", "Hall 118", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 33, 25, 24, "Wednesday", 0, "A", "Dr. Layla Ibrahim", "Lab 215", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 34, 30, 72, "Thursday", 0, "A", "Dr. Hassan Mohamed", "Hall 119", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 35, 25, 73, "Sunday", 0, "A", "Dr. Nour Ahmed", "Lab 216", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 36, 30, 74, "Monday", 0, "A", "Dr. Khalid Salem", "Hall 120", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 37, 30, 25, "Tuesday", 0, "A", "Dr. Ahmed Hassan", "Hall 121", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 38, 25, 26, "Wednesday", 0, "A", "Dr. Fatima Ali", "Lab 217", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 39, 30, 27, "Thursday", 0, "A", "Dr. Omar Khalil", "Hall 122", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 40, 25, 28, "Sunday", 0, "A", "Dr. Mariam Said", "Lab 218", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 41, 30, 29, "Monday", 0, "A", "Dr. Youssef Mahmoud", "Hall 123", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 42, 25, 30, "Tuesday", 0, "A", "Dr. Layla Ibrahim", "Lab 219", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 43, 30, 75, "Wednesday", 0, "A", "Dr. Hassan Mohamed", "Hall 124", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 44, 25, 76, "Thursday", 0, "A", "Dr. Nour Ahmed", "Lab 220", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 45, 30, 77, "Sunday", 0, "A", "Dr. Khalid Salem", "Hall 125", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 46, 30, 31, "Monday", 0, "A", "Dr. Ahmed Hassan", "Hall 126", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 47, 25, 32, "Tuesday", 0, "A", "Dr. Fatima Ali", "Lab 221", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 48, 30, 33, "Wednesday", 0, "A", "Dr. Omar Khalil", "Hall 127", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 49, 25, 34, "Thursday", 0, "A", "Dr. Mariam Said", "Lab 222", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 50, 30, 35, "Sunday", 0, "A", "Dr. Youssef Mahmoud", "Hall 128", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 51, 25, 36, "Monday", 0, "A", "Dr. Layla Ibrahim", "Lab 223", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 52, 30, 37, "Tuesday", 0, "A", "Dr. Hassan Mohamed", "Hall 129", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 53, 25, 38, "Wednesday", 0, "A", "Dr. Nour Ahmed", "Lab 224", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 54, 30, 78, "Thursday", 0, "A", "Dr. Khalid Salem", "Hall 130", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 55, 25, 79, "Sunday", 0, "A", "Dr. Ahmed Hassan", "Lab 225", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 56, 30, 80, "Monday", 0, "A", "Dr. Fatima Ali", "Hall 131", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 57, 25, 81, "Tuesday", 0, "A", "Dr. Omar Khalil", "Lab 226", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 58, 30, 82, "Wednesday", 0, "A", "Dr. Mariam Said", "Hall 132", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 59, 30, 39, "Thursday", 0, "A", "Dr. Youssef Mahmoud", "Hall 133", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 60, 25, 40, "Sunday", 0, "A", "Dr. Layla Ibrahim", "Lab 227", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 61, 30, 41, "Monday", 0, "A", "Dr. Hassan Mohamed", "Hall 134", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 62, 25, 42, "Tuesday", 0, "A", "Dr. Nour Ahmed", "Lab 228", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 63, 30, 43, "Wednesday", 0, "A", "Dr. Khalid Salem", "Hall 135", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 64, 25, 44, "Thursday", 0, "A", "Dr. Ahmed Hassan", "Lab 229", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 65, 30, 83, "Sunday", 0, "A", "Dr. Fatima Ali", "Hall 136", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 66, 25, 84, "Monday", 0, "A", "Dr. Omar Khalil", "Lab 230", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 67, 30, 85, "Tuesday", 0, "A", "Dr. Mariam Said", "Hall 137", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 68, 25, 86, "Wednesday", 0, "A", "Dr. Youssef Mahmoud", "Lab 231", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 69, 30, 45, "Thursday", 0, "A", "Dr. Layla Ibrahim", "Hall 138", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 70, 25, 46, "Sunday", 0, "A", "Dr. Hassan Mohamed", "Lab 232", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 71, 30, 47, "Monday", 0, "A", "Dr. Nour Ahmed", "Hall 139", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 72, 25, 48, "Tuesday", 0, "A", "Dr. Khalid Salem", "Lab 233", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 73, 30, 49, "Wednesday", 0, "A", "Dr. Ahmed Hassan", "Hall 140", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 74, 25, 50, "Thursday", 0, "A", "Dr. Fatima Ali", "Lab 234", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 75, 30, 87, "Sunday", 0, "A", "Dr. Omar Khalil", "Hall 141", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 76, 25, 88, "Monday", 0, "A", "Dr. Mariam Said", "Lab 235", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 77, 30, 89, "Tuesday", 0, "A", "Dr. Youssef Mahmoud", "Hall 142", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 78, 25, 90, "Wednesday", 0, "A", "Dr. Layla Ibrahim", "Lab 236", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 79, 30, 51, "Thursday", 0, "A", "Dr. Hassan Mohamed", "Hall 143", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 80, 25, 52, "Sunday", 0, "A", "Dr. Nour Ahmed", "Lab 237", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 81, 30, 53, "Monday", 0, "A", "Dr. Khalid Salem", "Hall 144", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 82, 25, 54, "Tuesday", 0, "A", "Dr. Ahmed Hassan", "Lab 238", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 83, 30, 55, "Wednesday", 0, "A", "Dr. Fatima Ali", "Hall 145", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 84, 25, 56, "Thursday", 0, "A", "Dr. Omar Khalil", "Lab 239", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 85, 30, 91, "Sunday", 0, "A", "Dr. Mariam Said", "Hall 146", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 86, 25, 92, "Monday", 0, "A", "Dr. Youssef Mahmoud", "Lab 240", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 87, 30, 93, "Tuesday", 0, "A", "Dr. Layla Ibrahim", "Hall 147", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 88, 25, 94, "Wednesday", 0, "A", "Dr. Hassan Mohamed", "Lab 241", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 89, 30, 57, "Thursday", 0, "A", "Dr. Nour Ahmed", "Hall 148", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 90, 25, 58, "Sunday", 0, "A", "Dr. Khalid Salem", "Lab 242", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 91, 30, 59, "Monday", 0, "A", "Dr. Ahmed Hassan", "Hall 149", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 92, 25, 60, "Tuesday", 0, "A", "Dr. Fatima Ali", "Lab 243", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 93, 30, 61, "Wednesday", 0, "A", "Dr. Omar Khalil", "Hall 150", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 94, 25, 62, "Thursday", 0, "A", "Dr. Mariam Said", "Lab 244", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 95, 30, 95, "Sunday", 0, "A", "Dr. Youssef Mahmoud", "Hall 151", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 96, 25, 96, "Monday", 0, "A", "Dr. Layla Ibrahim", "Lab 245", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 97, 30, 97, "Tuesday", 0, "A", "Dr. Hassan Mohamed", "Hall 152", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 98, 25, 98, "Wednesday", 0, "A", "Dr. Nour Ahmed", "Lab 246", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" }
                });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1906));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1916));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1919));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1921));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1923));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1924));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1926));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1930));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1931));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1933));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1934));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1936));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1937));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1939));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1940));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1943));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1944));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1946));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1947));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 3, 30, 689, DateTimeKind.Utc).AddTicks(1949));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 7, "Sunday", "Sunday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 8, "Monday", "Monday 14:00-16:00" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 31, "Tuesday", "Tuesday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 32, "Wednesday", "Wednesday 14:00-16:00" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 39, "Thursday", "Thursday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 40, "Sunday", "Sunday 14:00-16:00" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CourseId", "Day", "Schedule" },
                values: new object[] { 51, "Wednesday", "Wednesday 10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CourseId", "Day", "Instructor", "Schedule", "TimeSlot" },
                values: new object[] { 52, "Thursday", "Dr. Aisha Farouk", "Thursday 14:00-15:30", "14:00-15:30" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9946));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9962));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9964));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9966));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9968));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9969));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9971));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9972));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9974));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9975));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9977));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9986));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9987));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9988));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9990));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9991));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9993));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9994));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9996));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 52, 35, 282, DateTimeKind.Utc).AddTicks(9998));
        }
    }
}
