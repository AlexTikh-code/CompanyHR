using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompanyHR.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectEndDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "EndDate",
                table: "Projects",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Projects");
        }
    }
}
