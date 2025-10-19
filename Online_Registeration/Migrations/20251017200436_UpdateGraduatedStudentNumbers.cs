using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Online_Registeration.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGraduatedStudentNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7432));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7442));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7445));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7447));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7448));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7450));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7453));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7455));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7457));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7458));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7460));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7461));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7463));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7464));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7466), "2120137" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7468), "2220138" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7469), "2320139" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7471), "2420140" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7472), "2520141" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 4, 35, 488, DateTimeKind.Utc).AddTicks(7473), "2120142" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6249));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6251));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6254));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6255));

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6259), "1920137" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6261), "1920138" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6263), "1920139" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6264), "1920140" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6265), "1920141" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "RegistrationNumber" },
                values: new object[] { new DateTime(2025, 10, 17, 20, 1, 23, 712, DateTimeKind.Utc).AddTicks(6267), "1920142" });
        }
    }
}
