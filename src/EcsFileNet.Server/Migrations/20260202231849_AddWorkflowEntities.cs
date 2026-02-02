using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcsFileNet.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkflowEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkflowStage",
                table: "Documents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "WorkflowAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedToUsername = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    AssignedToDisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Stage = table.Column<int>(type: "int", nullable: false),
                    AssignmentNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AssignedByUsername = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    AssignedByDisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowAssignments_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CommentType = table.Column<int>(type: "int", nullable: false),
                    AtStage = table.Column<int>(type: "int", nullable: false),
                    AuthorUsername = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    AuthorDisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowComments_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowTransitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStage = table.Column<int>(type: "int", nullable: false),
                    ToStage = table.Column<int>(type: "int", nullable: false),
                    ActorUsername = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ActorDisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    TransitionedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowTransitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowTransitions_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowAssignments_AssignedToUsername_IsActive",
                table: "WorkflowAssignments",
                columns: new[] { "AssignedToUsername", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowAssignments_DocumentId",
                table: "WorkflowAssignments",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowComments_CreatedAt",
                table: "WorkflowComments",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowComments_DocumentId",
                table: "WorkflowComments",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_DocumentId",
                table: "WorkflowTransitions",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_TransitionedAt",
                table: "WorkflowTransitions",
                column: "TransitionedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkflowAssignments");

            migrationBuilder.DropTable(
                name: "WorkflowComments");

            migrationBuilder.DropTable(
                name: "WorkflowTransitions");

            migrationBuilder.DropColumn(
                name: "WorkflowStage",
                table: "Documents");
        }
    }
}
