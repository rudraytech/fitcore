using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMS.Web.Migrations
{
    /// <inheritdoc />
    public partial class SMSV_4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactPersonPhoneNumber",
                table: "SchoolGroupRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortSchoolName",
                table: "SchoolGroupRegistrations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactPersonPhoneNumber",
                table: "SchoolGroupRegistrations");

            migrationBuilder.DropColumn(
                name: "ShortSchoolName",
                table: "SchoolGroupRegistrations");
        }
    }
}
