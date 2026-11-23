using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserNameAndEmailToUserSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "UserSettings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "UserSettings",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "UserSettings");
        }
    }
}
