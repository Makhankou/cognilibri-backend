using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookItemCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemCode",
                table: "BookItems",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                defaultValue: "");

            // Backfill for every existing copy, also those registered through the app,
            // which the seed updates below don't cover. The code is the id in Crockford
            // Base32 (6 digits, zero-padded) plus the same Luhn mod 32 check character
            // as ItemCode.Generate(), so it passes the check like any new code.
            // It must run before the unique index is created.
            migrationBuilder.Sql(@"
DECLARE @alphabet char(32) = '0123456789ABCDEFGHJKMNPQRSTVWXYZ';

UPDATE item
SET ItemCode = code.Body + SUBSTRING(@alphabet, (32 - code.LuhnSum % 32) % 32 + 1, 1)
FROM BookItems AS item
CROSS APPLY (SELECT
    D5 = item.Id / 33554432 % 32,
    D4 = item.Id / 1048576 % 32,
    D3 = item.Id / 32768 % 32,
    D2 = item.Id / 1024 % 32,
    D1 = item.Id / 32 % 32,
    D0 = item.Id % 32) AS digit
CROSS APPLY (SELECT
    Body = SUBSTRING(@alphabet, digit.D5 + 1, 1) + SUBSTRING(@alphabet, digit.D4 + 1, 1)
        + SUBSTRING(@alphabet, digit.D3 + 1, 1) + SUBSTRING(@alphabet, digit.D2 + 1, 1)
        + SUBSTRING(@alphabet, digit.D1 + 1, 1) + SUBSTRING(@alphabet, digit.D0 + 1, 1),
    -- From the right, every second digit is doubled (D0, D2, D4). A doubled value
    -- of 32 or more counts as its two base-32 digits added together.
    LuhnSum = digit.D1 + digit.D3 + digit.D5
        + 2 * digit.D0 / 32 + 2 * digit.D0 % 32
        + 2 * digit.D2 / 32 + 2 * digit.D2 % 32
        + 2 * digit.D4 / 32 + 2 * digit.D4 % 32) AS code;");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "ItemCode",
                value: "000001Y");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "ItemCode",
                value: "000002W");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "ItemCode",
                value: "000003T");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "ItemCode",
                value: "000004R");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "ItemCode",
                value: "000005P");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "ItemCode",
                value: "000006M");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "ItemCode",
                value: "000007J");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "ItemCode",
                value: "000008G");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "ItemCode",
                value: "000009E");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "ItemCode",
                value: "00000AC");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "ItemCode",
                value: "00000BA");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "ItemCode",
                value: "00000C8");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "ItemCode",
                value: "00000D6");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "ItemCode",
                value: "00000E4");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "ItemCode",
                value: "00000F2");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "ItemCode",
                value: "00000GZ");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "ItemCode",
                value: "00000HX");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "ItemCode",
                value: "00000JV");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "ItemCode",
                value: "00000KS");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "ItemCode",
                value: "00000MQ");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 21,
                column: "ItemCode",
                value: "00000NN");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 22,
                column: "ItemCode",
                value: "00000PK");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 23,
                column: "ItemCode",
                value: "00000QH");

            migrationBuilder.UpdateData(
                table: "BookItems",
                keyColumn: "Id",
                keyValue: 24,
                column: "ItemCode",
                value: "00000RF");

            migrationBuilder.CreateIndex(
                name: "IX_BookItems_ItemCode",
                table: "BookItems",
                column: "ItemCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BookItems_ItemCode",
                table: "BookItems");

            migrationBuilder.DropColumn(
                name: "ItemCode",
                table: "BookItems");
        }
    }
}
