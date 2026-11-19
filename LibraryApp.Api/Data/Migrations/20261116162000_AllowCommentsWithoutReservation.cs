using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AllowCommentsWithoutReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BookReviews_ReservationId",
                table: "BookReviews");

            migrationBuilder.AlterColumn<int>(
                name: "ReservationId",
                table: "BookReviews",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_BookReviews_ReservationId",
                table: "BookReviews",
                column: "ReservationId",
                unique: true,
                filter: "[ReservationId] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_BookReviews_HasContent",
                table: "BookReviews",
                sql: "[Rating] IS NOT NULL OR [Comment] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_BookReviews_RatingNeedsReservation",
                table: "BookReviews",
                sql: "[ReservationId] IS NOT NULL OR [Rating] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BookReviews_ReservationId",
                table: "BookReviews");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BookReviews_HasContent",
                table: "BookReviews");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BookReviews_RatingNeedsReservation",
                table: "BookReviews");

            migrationBuilder.AlterColumn<int>(
                name: "ReservationId",
                table: "BookReviews",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookReviews_ReservationId",
                table: "BookReviews",
                column: "ReservationId",
                unique: true);
        }
    }
}
