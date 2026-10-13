using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryApp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BookCategoriesManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Books_BookId",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_BookId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "BookId",
                table: "Categories");

            migrationBuilder.CreateTable(
                name: "BookCategory",
                columns: table => new
                {
                    BookId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookCategory", x => new { x.BookId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_BookCategory_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookCategory_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Copies", "CoverUrl", "Rating", "RatingCount", "Title" },
                values: new object[,]
                {
                    { 1, "Charles Petzold", 2, "https://covers.openlibrary.org/b/isbn/9780470229057-L.jpg?default=false", 4.2199999999999998, 18, "The Annotated Turing: A Guided Tour Through Alan Turing's Historic Paper on Computability and the Turing Machine" },
                    { 2, "Robert Sedgewick, Kevin Wayne", 2, "https://covers.openlibrary.org/b/isbn/9780321573513-L.jpg?default=false", 4.2199999999999998, 31, "Algorithms" },
                    { 3, "Andy Hunt, Dave Thomas", 0, "https://covers.openlibrary.org/b/isbn/9780201616224-L.jpg?default=false", 4.2199999999999998, 42, "The Pragmatic Programmer" },
                    { 4, "Steve Krug", 2, "https://covers.openlibrary.org/b/isbn/9780321965516-L.jpg?default=false", 4.25, 27, "Don't Make Me Think, Revisited" },
                    { 5, "Chip Heath, Dan Heath", 2, "https://covers.openlibrary.org/b/isbn/9781400064281-L.jpg?default=false", 3.9500000000000002, 12, "Made to Stick" },
                    { 6, "Aurélien Géron", 0, "https://covers.openlibrary.org/b/isbn/9781492032649-L.jpg?default=false", 4.54, 23, "Hands-on Machine Learning with Scikit-Learn, Keras, and TensorFlow" },
                    { 7, "Brian Clegg", 2, null, 3.1699999999999999, 6, "Big Data" },
                    { 8, "Simon Singh", 2, "https://covers.openlibrary.org/b/isbn/9780385495325-L.jpg?default=false", 4.0300000000000002, 9, "The Code Book: The Science of Secrecy from Ancient Egypt to Quantum Cryptography" },
                    { 9, "Martin Fowler", 2, "https://covers.openlibrary.org/b/isbn/9780321127426-L.jpg?default=false", 3.1699999999999999, 14, "Patterns of Enterprise Application Architecture" },
                    { 10, "Nick Bostrom", 0, "https://covers.openlibrary.org/b/isbn/9780199678112-L.jpg?default=false", 4.54, 8, "Superintelligence: Paths, Dangers, Strategies" },
                    { 11, "Gayle Laakmann McDowell", 2, "https://covers.openlibrary.org/b/isbn/9780984782857-L.jpg?default=false", 3.9500000000000002, 35, "Cracking the Coding Interview: 150 Programming Questions and Solutions" },
                    { 12, "Robert C. Martin", 2, "https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg?default=false", null, 0, "Clean Code" }
                });

            migrationBuilder.InsertData(
                table: "BookCategory",
                columns: new[] { "BookId", "CategoryId" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 2, 2 },
                    { 2, 5 },
                    { 3, 5 },
                    { 3, 6 },
                    { 4, 4 },
                    { 5, 1 },
                    { 6, 3 },
                    { 6, 5 },
                    { 7, 1 },
                    { 7, 3 },
                    { 8, 2 },
                    { 9, 5 },
                    { 10, 2 },
                    { 10, 3 },
                    { 11, 2 },
                    { 11, 5 },
                    { 12, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookCategory_CategoryId",
                table: "BookCategory",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookCategory");

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.AddColumn<int>(
                name: "BookId",
                table: "Categories",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "BookId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_BookId",
                table: "Categories",
                column: "BookId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Books_BookId",
                table: "Categories",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id");
        }
    }
}
