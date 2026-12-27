using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZapisNaHurtky.Migrations
{
    /// <inheritdoc />
    public partial class AddEnrollmentUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Enrollments",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Enrollments");
        }
    }
}
