using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HireMe.MSSQL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddJobMatchRequirements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MatchedRequirementsJson",
                table: "Analyses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MissingRequirementsJson",
                table: "Analyses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MatchedRequirementsJson",
                table: "Analyses");

            migrationBuilder.DropColumn(
                name: "MissingRequirementsJson",
                table: "Analyses");
        }
    }
}
