using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class property_chanegs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "description",
                table: "dogs",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "age",
                table: "dogs",
                newName: "Age");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "dogs",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Age",
                table: "dogs",
                newName: "age");
        }
    }
}
