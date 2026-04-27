using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameTrackr.API.Migrations
{
    /// <inheritdoc />
    public partial class AddDisplayUsername : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayUsername",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayUsername",
                table: "Users");
        }
    }
}
