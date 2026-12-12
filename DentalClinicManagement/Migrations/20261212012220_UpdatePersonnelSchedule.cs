using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalClinicManagement.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePersonnelSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "Personnels");

            migrationBuilder.AddColumn<string>(
                name: "DutyDays",
                table: "Personnels",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "EndTime",
                table: "Personnels",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "StartTime",
                table: "Personnels",
                type: "time",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DutyDays",
                table: "Personnels");

            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "Personnels");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "Personnels");

            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Personnels",
                type: "int",
                nullable: true);
        }
    }
}
