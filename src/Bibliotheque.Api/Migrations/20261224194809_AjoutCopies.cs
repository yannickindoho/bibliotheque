using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bibliotheque.Api.Migrations
{
    /// <inheritdoc />
    public partial class AjoutCopies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Copies",
                table: "Books",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Books_Copies",
                table: "Books",
                sql: "Copies >= 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Books_Copies",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Copies",
                table: "Books");
        }
    }
}
