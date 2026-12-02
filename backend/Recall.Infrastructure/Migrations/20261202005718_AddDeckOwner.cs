using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recall.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeckOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No hay usuario al que asignar los mazos existentes y la columna es obligatoria
            migrationBuilder.Sql("DELETE FROM Cards;");
            migrationBuilder.Sql("DELETE FROM Decks;");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Decks",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Decks_UserId",
                table: "Decks",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Decks_Users_UserId",
                table: "Decks",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Decks_Users_UserId",
                table: "Decks");

            migrationBuilder.DropIndex(
                name: "IX_Decks_UserId",
                table: "Decks");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Decks");
        }
    }
}
