using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcsFileNet.Desktop.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOcrStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OcrStatus",
                table: "Documents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OcrStatus",
                table: "Documents");
        }
    }
}
