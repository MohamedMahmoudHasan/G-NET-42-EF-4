using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace G_NET_42_EF_4.Migrations
{
    /// <inheritdoc />
    public partial class seedingDatamig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber", "Email", "FullName", "HireDate", "ManagerId", "Manager_PhoneNumber" },
                values: new object[,]
                {
                    { 1, "123 Nile St, Cairo", "Cairo Main Branch", "02-22334455", "ahmed.ali@bank.com", "Ahmed Ali", new DateTime(2020, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "01012345678" },
                    { 2, "456 Corniche, Alex", "Alexandria Branch", "03-33445566", "samy.m@bank.com", "Samy Mohamed", new DateTime(2021, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "01187654321" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: 2);
        }
    }
}
