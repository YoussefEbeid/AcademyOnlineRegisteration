using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class AddBasicCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "Credits", "Department", "Description", "Prerequisites", "Title" },
                values: new object[,]
                {
                    { 99, "ME104", 3, "Mechanical Engineering", "Mathematical foundations for engineering", "None", "Engineering Mathematics" },
                    { 100, "ME105", 3, "Mechanical Engineering", "Physics principles for engineers", "None", "Engineering Physics" },
                    { 101, "ME106", 3, "Mechanical Engineering", "Chemical principles for engineers", "None", "Engineering Chemistry" },
                    { 102, "ME107", 2, "Mechanical Engineering", "Written and oral technical communication", "None", "Technical Communication" },
                    { 103, "ME108", 2, "Mechanical Engineering", "Professional ethics in engineering", "None", "Engineering Ethics" },
                    { 104, "EE104", 3, "Electrical Engineering", "Mathematical foundations for electrical engineering", "None", "Engineering Mathematics" },
                    { 105, "EE105", 3, "Electrical Engineering", "Physics principles for electrical engineers", "None", "Engineering Physics" },
                    { 106, "EE106", 3, "Electrical Engineering", "Chemical principles for electrical engineers", "None", "Engineering Chemistry" },
                    { 107, "EE107", 2, "Electrical Engineering", "Written and oral technical communication", "None", "Technical Communication" },
                    { 108, "EE108", 2, "Electrical Engineering", "Professional ethics in electrical engineering", "None", "Engineering Ethics" },
                    { 109, "CE104", 3, "Civil Engineering", "Mathematical foundations for civil engineering", "None", "Engineering Mathematics" },
                    { 110, "CE105", 3, "Civil Engineering", "Physics principles for civil engineers", "None", "Engineering Physics" },
                    { 111, "CE106", 3, "Civil Engineering", "Chemical principles for civil engineers", "None", "Engineering Chemistry" },
                    { 112, "CE107", 2, "Civil Engineering", "Written and oral technical communication", "None", "Technical Communication" },
                    { 113, "CE108", 2, "Civil Engineering", "Professional ethics in civil engineering", "None", "Engineering Ethics" },
                    { 114, "ChE104", 3, "Chemical Engineering", "Mathematical foundations for chemical engineering", "None", "Engineering Mathematics" },
                    { 115, "ChE105", 3, "Chemical Engineering", "Physics principles for chemical engineers", "None", "Engineering Physics" },
                    { 116, "ChE106", 3, "Chemical Engineering", "Chemical principles for chemical engineers", "None", "Engineering Chemistry" },
                    { 117, "ChE107", 2, "Chemical Engineering", "Written and oral technical communication", "None", "Technical Communication" },
                    { 118, "ChE108", 2, "Chemical Engineering", "Professional ethics in chemical engineering", "None", "Engineering Ethics" },
                    { 119, "MarE104", 3, "Marine Engineering", "Mathematical foundations for marine engineering", "None", "Marine Mathematics" },
                    { 120, "MarE105", 3, "Marine Engineering", "Physics principles for marine engineers", "None", "Marine Physics" },
                    { 121, "MarE106", 3, "Marine Engineering", "Chemical principles for marine engineers", "None", "Marine Chemistry" },
                    { 122, "MarE107", 2, "Marine Engineering", "Written and oral technical communication", "None", "Technical Communication" },
                    { 123, "MarE108", 2, "Marine Engineering", "Professional ethics in marine engineering", "None", "Marine Ethics" },
                    { 124, "CS105", 3, "Computer Science", "Mathematical foundations for computer science", "None", "Computer Mathematics" },
                    { 125, "CS106", 3, "Computer Science", "Physics principles for computer scientists", "None", "Computer Physics" },
                    { 126, "CS107", 2, "Computer Science", "Written and oral technical communication", "None", "Technical Communication" },
                    { 127, "CS108", 2, "Computer Science", "Professional ethics in computing", "None", "Professional Ethics" },
                    { 128, "CS109", 3, "Computer Science", "Basic algorithmic thinking", "None", "Introduction to Algorithms" },
                    { 129, "IS105", 3, "Information Systems", "Mathematical foundations for business systems", "None", "Business Mathematics" },
                    { 130, "IS106", 2, "Information Systems", "Communication skills for business", "None", "Business Communication" },
                    { 131, "IS107", 2, "Information Systems", "Professional ethics in business systems", "None", "Professional Ethics" },
                    { 132, "IS108", 3, "Information Systems", "Basic business concepts", "None", "Introduction to Business" },
                    { 133, "SE105", 3, "Software Engineering", "Mathematical foundations for software engineering", "None", "Software Mathematics" },
                    { 134, "SE106", 3, "Software Engineering", "Physics principles for software engineers", "None", "Software Physics" },
                    { 135, "SE107", 2, "Software Engineering", "Written and oral technical communication", "None", "Technical Communication" },
                    { 136, "SE108", 2, "Software Engineering", "Professional ethics in software engineering", "None", "Professional Ethics" },
                    { 137, "SE109", 3, "Software Engineering", "Basic software concepts", "None", "Introduction to Software" },
                    { 138, "BA105", 3, "Business Administration", "Mathematical foundations for business", "None", "Business Mathematics" },
                    { 139, "BA106", 2, "Business Administration", "Communication skills for business professionals", "None", "Business Communication" },
                    { 140, "BA107", 2, "Business Administration", "Professional ethics in business", "None", "Business Ethics" },
                    { 141, "BA108", 3, "Business Administration", "Basic economic principles", "None", "Introduction to Economics" },
                    { 142, "BA109", 3, "Business Administration", "Basic accounting principles", "None", "Introduction to Accounting" },
                    { 143, "IB105", 3, "International Business", "Mathematical foundations for international business", "None", "International Mathematics" },
                    { 144, "IB106", 2, "International Business", "Communication skills for international business", "None", "International Communication" },
                    { 145, "IB107", 2, "International Business", "Professional ethics in international business", "None", "International Ethics" },
                    { 146, "IB108", 3, "International Business", "Basic international trade concepts", "None", "Introduction to International Trade" },
                    { 147, "IB109", 3, "International Business", "Understanding different cultures in business", "None", "Cultural Studies" }
                });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8247));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8284));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8287));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8289));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8292));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8294));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8297));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8303));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8305));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8322));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8324));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8329));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8333));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8339));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8340));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8344));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8346));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8349));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8353));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 21, 16, 6, 990, DateTimeKind.Utc).AddTicks(8363));

            migrationBuilder.InsertData(
                table: "Sections",
                columns: new[] { "Id", "Capacity", "CourseId", "Day", "EnrolledCount", "Group", "Instructor", "Room", "Schedule", "SectionNumber", "SectionType", "TimeSlot" },
                values: new object[,]
                {
                    { 99, 30, 99, "Monday", 0, "A", "Dr. Ahmed Hassan", "Hall 153", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 100, 25, 100, "Tuesday", 0, "A", "Dr. Fatima Ali", "Lab 247", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 101, 30, 101, "Wednesday", 0, "A", "Dr. Omar Khalil", "Hall 154", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 102, 25, 102, "Thursday", 0, "A", "Dr. Mariam Said", "Lab 248", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 103, 30, 103, "Sunday", 0, "A", "Dr. Youssef Mahmoud", "Hall 155", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 104, 30, 104, "Monday", 0, "A", "Dr. Layla Ibrahim", "Hall 156", "Monday 14:00-16:00", "001", "Lecture", "14:00-16:00" },
                    { 105, 25, 105, "Tuesday", 0, "A", "Dr. Hassan Mohamed", "Lab 249", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 106, 30, 106, "Wednesday", 0, "A", "Dr. Nour Ahmed", "Hall 157", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 107, 25, 107, "Thursday", 0, "A", "Dr. Khalid Salem", "Lab 250", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 108, 30, 108, "Sunday", 0, "A", "Dr. Ahmed Hassan", "Hall 158", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 109, 30, 109, "Monday", 0, "A", "Dr. Fatima Ali", "Hall 159", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 110, 25, 110, "Tuesday", 0, "A", "Dr. Omar Khalil", "Lab 251", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 111, 30, 111, "Wednesday", 0, "A", "Dr. Mariam Said", "Hall 160", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 112, 25, 112, "Thursday", 0, "A", "Dr. Youssef Mahmoud", "Lab 252", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 113, 30, 113, "Sunday", 0, "A", "Dr. Layla Ibrahim", "Hall 161", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 114, 30, 114, "Monday", 0, "A", "Dr. Hassan Mohamed", "Hall 162", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 115, 25, 115, "Tuesday", 0, "A", "Dr. Nour Ahmed", "Lab 253", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 116, 30, 116, "Wednesday", 0, "A", "Dr. Khalid Salem", "Hall 163", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 117, 25, 117, "Thursday", 0, "A", "Dr. Ahmed Hassan", "Lab 254", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 118, 30, 118, "Sunday", 0, "A", "Dr. Fatima Ali", "Hall 164", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 119, 30, 119, "Monday", 0, "A", "Dr. Omar Khalil", "Hall 165", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 120, 25, 120, "Tuesday", 0, "A", "Dr. Mariam Said", "Lab 255", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 121, 30, 121, "Wednesday", 0, "A", "Dr. Youssef Mahmoud", "Hall 166", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 122, 25, 122, "Thursday", 0, "A", "Dr. Layla Ibrahim", "Lab 256", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 123, 30, 123, "Sunday", 0, "A", "Dr. Hassan Mohamed", "Hall 167", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 124, 30, 124, "Monday", 0, "A", "Dr. Nour Ahmed", "Hall 168", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 125, 25, 125, "Tuesday", 0, "A", "Dr. Khalid Salem", "Lab 257", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 126, 30, 126, "Wednesday", 0, "A", "Dr. Ahmed Hassan", "Hall 169", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 127, 25, 127, "Thursday", 0, "A", "Dr. Fatima Ali", "Lab 258", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 128, 30, 128, "Sunday", 0, "A", "Dr. Omar Khalil", "Hall 170", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 129, 30, 129, "Monday", 0, "A", "Dr. Mariam Said", "Hall 171", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 130, 25, 130, "Tuesday", 0, "A", "Dr. Youssef Mahmoud", "Lab 259", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 131, 30, 131, "Wednesday", 0, "A", "Dr. Layla Ibrahim", "Hall 172", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 132, 25, 132, "Thursday", 0, "A", "Dr. Hassan Mohamed", "Lab 260", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 133, 30, 133, "Monday", 0, "A", "Dr. Nour Ahmed", "Hall 173", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 134, 25, 134, "Tuesday", 0, "A", "Dr. Khalid Salem", "Lab 261", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 135, 30, 135, "Wednesday", 0, "A", "Dr. Ahmed Hassan", "Hall 174", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 136, 25, 136, "Thursday", 0, "A", "Dr. Fatima Ali", "Lab 262", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 137, 30, 137, "Sunday", 0, "A", "Dr. Omar Khalil", "Hall 175", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 138, 30, 138, "Monday", 0, "A", "Dr. Mariam Said", "Hall 176", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 139, 25, 139, "Tuesday", 0, "A", "Dr. Youssef Mahmoud", "Lab 263", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 140, 30, 140, "Wednesday", 0, "A", "Dr. Layla Ibrahim", "Hall 177", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 141, 25, 141, "Thursday", 0, "A", "Dr. Hassan Mohamed", "Lab 264", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 142, 30, 142, "Sunday", 0, "A", "Dr. Nour Ahmed", "Hall 178", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 143, 30, 143, "Monday", 0, "A", "Dr. Khalid Salem", "Hall 179", "Monday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 144, 25, 144, "Tuesday", 0, "A", "Dr. Ahmed Hassan", "Lab 265", "Tuesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 145, 30, 145, "Wednesday", 0, "A", "Dr. Fatima Ali", "Hall 180", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 146, 25, 146, "Thursday", 0, "A", "Dr. Omar Khalil", "Lab 266", "Thursday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 147, 30, 147, "Sunday", 0, "A", "Dr. Mariam Said", "Hall 181", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 147);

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
    }
}
