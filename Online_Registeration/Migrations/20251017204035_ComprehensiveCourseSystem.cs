using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class ComprehensiveCourseSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Department", "Description", "Title" },
                values: new object[] { "ME101", "Mechanical Engineering", "Fundamentals of statics and dynamics", "Engineering Mechanics" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Credits", "Department", "Description", "Prerequisites", "Title" },
                values: new object[] { "ME102", 2, "Mechanical Engineering", "Technical drawing and CAD basics", "None", "Engineering Drawing" });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "Credits", "Department", "Description", "Prerequisites", "Title" },
                values: new object[,]
                {
                    { 3, "ME201", 3, "Mechanical Engineering", "Heat and energy transfer principles", "ME101", "Thermodynamics" },
                    { 4, "ME202", 3, "Mechanical Engineering", "Fluid behavior and properties", "ME101", "Fluid Mechanics" },
                    { 5, "ME301", 3, "Mechanical Engineering", "Design of mechanical components", "ME201,ME202", "Machine Design" },
                    { 6, "ME302", 3, "Mechanical Engineering", "Production and manufacturing techniques", "ME201", "Manufacturing Processes" },
                    { 7, "EE101", 3, "Electrical Engineering", "Basic electrical circuits", "None", "Circuit Analysis" },
                    { 8, "EE102", 3, "Electrical Engineering", "Boolean algebra and digital circuits", "None", "Digital Logic Design" },
                    { 9, "EE201", 3, "Electrical Engineering", "Semiconductor devices and circuits", "EE101", "Electronics" },
                    { 10, "EE202", 3, "Electrical Engineering", "Signal processing fundamentals", "EE101", "Signals and Systems" },
                    { 11, "EE301", 3, "Electrical Engineering", "Electrical power generation and distribution", "EE201", "Power Systems" },
                    { 12, "EE302", 3, "Electrical Engineering", "Automatic control theory", "EE202", "Control Systems" },
                    { 13, "CE101", 3, "Civil Engineering", "Properties of construction materials", "None", "Engineering Materials" },
                    { 14, "CE102", 3, "Civil Engineering", "Land measurement techniques", "None", "Surveying" },
                    { 15, "CE201", 3, "Civil Engineering", "Analysis of structures under loads", "CE101", "Structural Analysis" },
                    { 16, "CE202", 3, "Civil Engineering", "Reinforced concrete structures", "CE201", "Concrete Design" },
                    { 17, "CE301", 3, "Civil Engineering", "Road design and construction", "CE102", "Highway Engineering" },
                    { 18, "CE302", 3, "Civil Engineering", "Water management and hydraulics", "CE101", "Water Resources" },
                    { 19, "ChE101", 3, "Chemical Engineering", "Material and energy balances", "None", "Chemical Process Calculations" },
                    { 20, "ChE102", 3, "Chemical Engineering", "Organic compounds and reactions", "None", "Organic Chemistry" },
                    { 21, "ChE201", 3, "Chemical Engineering", "Heat transfer mechanisms", "ChE101", "Heat Transfer" },
                    { 22, "ChE202", 3, "Chemical Engineering", "Mass transfer operations", "ChE101", "Mass Transfer" },
                    { 23, "ChE301", 3, "Chemical Engineering", "Design of chemical reactors", "ChE201,ChE202", "Chemical Reactor Design" },
                    { 24, "ChE302", 3, "Chemical Engineering", "Control of chemical processes", "ChE201", "Process Control" },
                    { 25, "MarE101", 3, "Marine Engineering", "Introduction to marine systems", "None", "Marine Engineering Fundamentals" },
                    { 26, "MarE102", 3, "Marine Engineering", "Ship building and structure", "None", "Ship Construction" },
                    { 27, "MarE201", 3, "Marine Engineering", "Ship propulsion systems", "MarE101", "Marine Propulsion" },
                    { 28, "MarE202", 3, "Marine Engineering", "Electrical systems on ships", "MarE101", "Marine Electrical Systems" },
                    { 29, "MarE301", 3, "Marine Engineering", "Maintenance of marine equipment", "MarE201", "Ship Maintenance" },
                    { 30, "MarE302", 3, "Marine Engineering", "Safety systems and procedures", "MarE201", "Marine Safety" },
                    { 31, "CS101", 3, "Computer Science", "Basic programming concepts", "None", "Introduction to Programming" },
                    { 32, "CS102", 1, "Computer Science", "Hands-on programming practice", "CS101", "Programming Lab" },
                    { 33, "CS103", 3, "Computer Science", "Computer hardware and software basics", "None", "Computer Fundamentals" },
                    { 34, "CS104", 3, "Computer Science", "Mathematical foundations for CS", "None", "Discrete Mathematics" },
                    { 35, "CS201", 3, "Computer Science", "Data organization and algorithms", "CS101", "Data Structures" },
                    { 36, "CS202", 3, "Computer Science", "Database design and management", "CS101", "Database Systems" },
                    { 37, "CS301", 3, "Computer Science", "System software and processes", "CS201", "Operating Systems" },
                    { 38, "CS302", 3, "Computer Science", "Network protocols and communication", "CS201", "Computer Networks" },
                    { 39, "IS101", 3, "Information Systems", "Introduction to business systems", "None", "Business Information Systems" },
                    { 40, "IS102", 3, "Information Systems", "Database design for business", "IS101", "Database Management" },
                    { 41, "IS201", 3, "Information Systems", "System development methodology", "IS102", "Systems Analysis and Design" },
                    { 42, "IS202", 3, "Information Systems", "Electronic commerce systems", "IS101", "E-Commerce" },
                    { 43, "IS301", 3, "Information Systems", "Managing IT projects", "IS201", "IT Project Management" },
                    { 44, "IS302", 3, "Information Systems", "Security in information systems", "IS201", "Information Security" },
                    { 45, "SE101", 3, "Software Engineering", "Introduction to software development", "None", "Software Engineering Fundamentals" },
                    { 46, "SE102", 3, "Software Engineering", "OOP principles and practices", "SE101", "Object-Oriented Programming" },
                    { 47, "SE201", 3, "Software Engineering", "Design patterns and architectures", "SE102", "Software Design Patterns" },
                    { 48, "SE202", 3, "Software Engineering", "Testing methodologies and tools", "SE101", "Software Testing" },
                    { 49, "SE301", 3, "Software Engineering", "Managing software projects", "SE201", "Software Project Management" },
                    { 50, "SE302", 3, "Software Engineering", "Quality standards and metrics", "SE202", "Software Quality Assurance" },
                    { 51, "BA101", 3, "Business Administration", "Fundamental management concepts", "None", "Principles of Management" },
                    { 52, "BA102", 3, "Business Administration", "Mathematical applications in business", "None", "Business Mathematics" },
                    { 53, "BA201", 3, "Business Administration", "Marketing strategies and principles", "BA101", "Marketing Management" },
                    { 54, "BA202", 3, "Business Administration", "Corporate finance and investment", "BA102", "Financial Management" },
                    { 55, "BA301", 3, "Business Administration", "Strategic planning and analysis", "BA201,BA202", "Strategic Management" },
                    { 56, "BA302", 3, "Business Administration", "Production and operations", "BA201", "Operations Management" },
                    { 57, "IB101", 3, "International Business", "Global business context", "None", "International Business Environment" },
                    { 58, "IB102", 3, "International Business", "Managing across cultures", "IB101", "Cross-Cultural Management" },
                    { 59, "IB201", 3, "International Business", "International marketing strategies", "IB101", "Global Marketing" },
                    { 60, "IB202", 3, "International Business", "Global financial markets", "IB101", "International Finance" },
                    { 61, "IB301", 3, "International Business", "Trade policies and practices", "IB201,IB202", "International Trade" },
                    { 62, "IB302", 3, "International Business", "International logistics and supply", "IB201", "Global Supply Chain" }
                });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Instructor", "Room" },
                values: new object[] { "Dr. Ahmed Hassan", "Hall 101" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Day", "Instructor", "Room", "Schedule", "SectionType", "TimeSlot" },
                values: new object[] { "Tuesday", "Dr. Fatima Ali", "Lab 201", "Tuesday 14:00-16:00", "Lab", "14:00-16:00" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4227));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4246));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4248));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4257));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4259));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4261));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4262));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4264));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4267));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4269));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4271));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4276));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4293));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4295));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4296));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4298));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4303));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4312));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4313));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 40, 33, 968, DateTimeKind.Utc).AddTicks(4314));

            migrationBuilder.InsertData(
                table: "Sections",
                columns: new[] { "Id", "Capacity", "CourseId", "Day", "EnrolledCount", "Group", "Instructor", "Room", "Schedule", "SectionNumber", "SectionType", "TimeSlot" },
                values: new object[,]
                {
                    { 3, 30, 7, "Sunday", 0, "A", "Dr. Omar Khalil", "Hall 102", "Sunday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 4, 25, 8, "Monday", 0, "A", "Dr. Mariam Said", "Lab 202", "Monday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 5, 30, 31, "Tuesday", 0, "A", "Dr. Youssef Mahmoud", "Hall 103", "Tuesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 6, 25, 32, "Wednesday", 0, "A", "Dr. Layla Ibrahim", "Lab 203", "Wednesday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 7, 30, 39, "Thursday", 0, "A", "Dr. Hassan Mohamed", "Hall 104", "Thursday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 8, 25, 40, "Sunday", 0, "A", "Dr. Nour Ahmed", "Lab 204", "Sunday 14:00-16:00", "001", "Lab", "14:00-16:00" },
                    { 9, 30, 51, "Wednesday", 0, "A", "Dr. Khalid Salem", "Hall 105", "Wednesday 10:00-11:30", "001", "Lecture", "10:00-11:30" },
                    { 10, 30, 52, "Thursday", 0, "A", "Dr. Aisha Farouk", "Hall 106", "Thursday 14:00-15:30", "001", "Lecture", "14:00-15:30" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Department", "Description", "Title" },
                values: new object[] { "CS101", "CS", "Basic programming concepts", "Introduction to Programming" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Credits", "Department", "Description", "Prerequisites", "Title" },
                values: new object[] { "CS205", 3, "CS", "Software design principles", "CS101", "Software Design" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Instructor", "Room" },
                values: new object[] { "Dr. Ahmed", "Hall 5" });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Day", "Instructor", "Room", "Schedule", "SectionType", "TimeSlot" },
                values: new object[] { "Saturday", "Dr. Mona", "Hall 8", "Saturday 10:00-11:30", "Lecture", "10:00-11:30" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8081));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8097));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8100));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8101));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8103));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8105));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8107));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8108));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8110));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8112));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8114));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8116));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8157));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8159));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8161));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8163));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8165));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8167));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8168));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 24, 28, 96, DateTimeKind.Utc).AddTicks(8170));
        }
    }
}
