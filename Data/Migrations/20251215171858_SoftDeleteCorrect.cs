using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibrarySol.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeleteCorrect : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Genres",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            table: "Loans",
            type: "boolean",
            nullable: false,
            defaultValue: false);

            migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            table: "Books",
            type: "boolean",
            nullable: false,
            defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Authors",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
