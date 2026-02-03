using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcsFileNet.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddBarcodeToDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "Documents",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documents_Barcode",
                table: "Documents",
                column: "Barcode",
                unique: true,
                filter: "[Barcode] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_Barcode",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "Barcode",
                table: "Documents");
        }
    }
}
