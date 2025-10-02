using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Caffè_Note.Migrations

{
    /// <inheritdoc />
    public partial class SchemaSync_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
    name: "Price",
    table: "MenuItems",
    type: "decimal(10,2)",
    nullable: false,
    oldClrType: typeof(decimal),
    oldType: "decimal(18,2)");


            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
    name: "IX_Categories_Name",
    table: "Categories",
    column: "Name");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categories_Name",
                table: "Categories");

            migrationBuilder.AlterColumn<decimal>(
    name: "Price",
    table: "MenuItems",
    type: "decimal(18,2)",
    nullable: false,
    oldClrType: typeof(decimal),
    oldType: "decimal(10,2)");


            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
