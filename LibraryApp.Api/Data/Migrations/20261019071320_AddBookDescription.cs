using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Books",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Mathematician Alan Turing invented an imaginary computer known as the Turing Machine; in an age before computers, he explored the concept of what it meant to be \"computable,\" creating the field of computability theory in the process, a foundation of present-day computer programming.\n\nThe book expands Turing's original 36-page paper with additional background chapters and extensive annotations; the author elaborates on and clarifies many of Turing's statements, making the original difficult-to-read document accessible to present day programmers, computer science majors, math geeks, and others.\n\nInterwoven into the narrative are the highlights of Turing's own life: his years at Cambridge and Princeton, his secret work in cryptanalysis during World War II, his involvement in seminal computer projects, his speculations about artificial intelligence, his arrest and prosecution for the crime of \"gross indecency,\" and his early death by apparent suicide at the age of 41.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "A survey of the most important algorithms and data structures in use today, from sorting and searching to graph processing and string algorithms, with implementations in Java.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Practical advice for software developers on writing flexible, maintainable code, from personal responsibility and career growth to architecture, testing and automation.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "A short, illustrated guide to web and mobile usability: how to design pages people understand at a glance, and how to run simple usability tests on your own.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Why some ideas survive and others die. The authors describe six principles (simplicity, unexpectedness, concreteness, credibility, emotions and stories) that make ideas memorable.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "A hands-on introduction to machine learning with Python, covering classic models with Scikit-Learn and deep neural networks with Keras and TensorFlow.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "A short introduction to big data: how huge amounts of information are collected and analysed, and what that means for business, science and privacy.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "The history of codes and code-breaking, from ancient Egypt and Mary Queen of Scots to the Enigma machine, public-key cryptography and quantum cryptography.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Description",
                value: "A catalogue of patterns for building enterprise applications, covering layering, domain logic, mapping objects to relational databases, web presentation and concurrency.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Description",
                value: "What happens when machines surpass humans in general intelligence? Nick Bostrom explores the paths that could lead to superintelligence, the dangers it could bring, and the strategies that might make its arrival survivable.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Description",
                value: "Interview preparation for software engineers: 150 programming questions with detailed solutions, plus advice on how technical interviews work and how to prepare for them.");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Description",
                value: "Principles, patterns and practices for writing clean code, illustrated with case studies that turn messy code into readable, maintainable code.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Books");
        }
    }
}
