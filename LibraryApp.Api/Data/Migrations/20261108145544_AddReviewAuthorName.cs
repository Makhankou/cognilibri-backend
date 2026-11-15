using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReviewAuthorName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuthorName",
                table: "BookReviews",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorName",
                table: "BookReviews");
        }
    }
}
