using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameTrackr.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSteamId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SteamId",
                table: "Users",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SteamId",
                table: "Users");
        }
    }
}
