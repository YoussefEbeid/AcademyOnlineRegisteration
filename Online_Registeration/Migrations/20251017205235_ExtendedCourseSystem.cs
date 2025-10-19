using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class ExtendedCourseSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "Credits", "Department", "Description", "Prerequisites", "Title" },
                values: new object[,]
                {
                    { 63, "ME401", 3, "Mechanical Engineering", "Advanced heat transfer concepts", "ME301", "Advanced Thermodynamics" },
                    { 64, "ME402", 3, "Mechanical Engineering", "Industrial robotics systems", "ME201", "Robotics and Automation" },
                    { 65, "ME403", 2, "Mechanical Engineering", "Economic analysis in engineering", "None", "Engineering Economics" },
                    { 66, "EE401", 3, "Electrical Engineering", "Electronic power conversion", "EE301", "Power Electronics" },
                    { 67, "EE402", 3, "Electrical Engineering", "Solar and wind energy systems", "EE201", "Renewable Energy Systems" },
                    { 68, "EE403", 3, "Electrical Engineering", "Advanced signal processing", "EE202", "Digital Signal Processing" },
                    { 69, "CE401", 3, "Civil Engineering", "Soil mechanics and foundations", "CE201", "Geotechnical Engineering" },
                    { 70, "CE402", 3, "Civil Engineering", "Water and waste treatment", "CE101", "Environmental Engineering" },
                    { 71, "CE403", 3, "Civil Engineering", "Traffic and transportation systems", "CE102", "Transportation Engineering" },
                    { 72, "ChE401", 3, "Chemical Engineering", "Oil and gas processing", "ChE301", "Petroleum Engineering" },
                    { 73, "ChE402", 3, "Chemical Engineering", "Environmental impact of chemicals", "ChE201", "Environmental Chemistry" },
                    { 74, "ChE403", 3, "Chemical Engineering", "Biological process engineering", "ChE202", "Biotechnology" },
                    { 75, "MarE401", 3, "Marine Engineering", "Offshore structures and systems", "MarE301", "Offshore Engineering" },
                    { 76, "MarE402", 3, "Marine Engineering", "Port design and operations", "MarE201", "Port Engineering" },
                    { 77, "MarE403", 3, "Marine Engineering", "Environmental aspects of marine engineering", "MarE101", "Marine Environmental Science" },
                    { 78, "CS401", 3, "Computer Science", "AI algorithms and applications", "CS301", "Artificial Intelligence" },
                    { 79, "CS402", 3, "Computer Science", "ML algorithms and data analysis", "CS201", "Machine Learning" },
                    { 80, "CS403", 3, "Computer Science", "Information security principles", "CS302", "Cybersecurity" },
                    { 81, "CS404", 3, "Computer Science", "Modern web technologies", "CS101", "Web Development" },
                    { 82, "CS405", 3, "Computer Science", "iOS and Android development", "CS201", "Mobile App Development" },
                    { 83, "IS401", 3, "Information Systems", "ERP systems implementation", "IS301", "Enterprise Resource Planning" },
                    { 84, "IS402", 3, "Information Systems", "Data analytics for business", "IS201", "Business Intelligence" },
                    { 85, "IS403", 3, "Information Systems", "Cloud platforms and services", "IS102", "Cloud Computing" },
                    { 86, "IS404", 3, "Information Systems", "Online marketing strategies", "IS101", "Digital Marketing" },
                    { 87, "SE401", 3, "Software Engineering", "Large-scale system design", "SE301", "Software Architecture" },
                    { 88, "SE402", 3, "Software Engineering", "Continuous integration and deployment", "SE201", "DevOps and Deployment" },
                    { 89, "SE403", 3, "Software Engineering", "Agile methodologies and practices", "SE101", "Agile Development" },
                    { 90, "SE404", 3, "Software Engineering", "Cross-platform mobile development", "SE102", "Mobile Software Development" },
                    { 91, "BA401", 3, "Business Administration", "Starting and managing new ventures", "BA301", "Entrepreneurship" },
                    { 92, "BA402", 3, "Business Administration", "Managing global organizations", "BA201", "International Management" },
                    { 93, "BA403", 3, "Business Administration", "Data-driven business decisions", "BA202", "Business Analytics" },
                    { 94, "BA404", 3, "Business Administration", "Effective leadership practices", "BA101", "Leadership and Team Management" },
                    { 95, "IB401", 3, "International Business", "Strategic planning for global markets", "IB301", "Global Strategy" },
                    { 96, "IB402", 3, "International Business", "Legal aspects of international business", "IB101", "International Law" },
                    { 97, "IB403", 3, "International Business", "Economic principles in global context", "IB202", "Global Economics" },
                    { 98, "IB404", 3, "International Business", "Cross-cultural negotiation skills", "IB102", "International Negotiations" }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 98);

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
        }
    }
}
