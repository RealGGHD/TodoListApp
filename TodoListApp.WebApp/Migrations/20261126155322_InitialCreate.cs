using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoListApp.WebApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TodoLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoLists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AssigneeId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TodoListId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_TodoLists_TodoListId",
                        column: x => x.TodoListId,
                        principalTable: "TodoLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TodoListShares",
                columns: table => new
                {
                    TodoListId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoListShares", x => new { x.TodoListId, x.UserId });
                    table.ForeignKey(
                        name: "FK_TodoListShares_TodoLists_TodoListId",
                        column: x => x.TodoListId,
                        principalTable: "TodoLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TaskId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaskTags",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskTags", x => new { x.TaskId, x.TagId });
                    table.ForeignKey(
                        name: "FK_TaskTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskTags_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "urgent" },
                    { 2, "work" },
                    { 3, "home" },
                    { 4, "study" }
                });

            migrationBuilder.InsertData(
                table: "TodoLists",
                columns: new[] { "Id", "Description", "OwnerId", "Title" },
                values: new object[,]
                {
                    { 1, "Tasks related to my job.", "7c9e6679-7425-40de-944b-e07fc1f90ae7", "Work" },
                    { 2, "Household chores and errands.", "7c9e6679-7425-40de-944b-e07fc1f90ae7", "Home" },
                    { 3, "University assignments.", "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d", "Study" }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssigneeId", "CreatedDate", "Description", "DueDate", "Status", "Title", "TodoListId" },
                values: new object[,]
                {
                    { 1, "7c9e6679-7425-40de-944b-e07fc1f90ae7", new DateTime(2026, 11, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Collect sales figures and build charts.", new DateTime(2026, 11, 20, 18, 0, 0, 0, DateTimeKind.Utc), "InProgress", "Prepare quarterly report", 1 },
                    { 2, "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d", new DateTime(2026, 11, 2, 10, 0, 0, 0, DateTimeKind.Utc), "Review open pull requests from the team.", new DateTime(2026, 12, 5, 18, 0, 0, 0, DateTimeKind.Utc), "NotStarted", "Review pull requests", 1 },
                    { 3, "7c9e6679-7425-40de-944b-e07fc1f90ae7", new DateTime(2026, 11, 3, 8, 30, 0, 0, DateTimeKind.Utc), "Milk, bread, eggs, vegetables.", new DateTime(2026, 11, 4, 20, 0, 0, 0, DateTimeKind.Utc), "Completed", "Buy groceries", 2 },
                    { 4, "7c9e6679-7425-40de-944b-e07fc1f90ae7", new DateTime(2026, 11, 5, 19, 0, 0, 0, DateTimeKind.Utc), null, null, "NotStarted", "Fix the kitchen tap", 2 },
                    { 5, "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d", new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Utc), "Project setup and Entity Framework configuration.", new DateTime(2026, 11, 21, 11, 30, 0, 0, DateTimeKind.Utc), "InProgress", "Finish ASP.NET Core checkup", 3 },
                    { 6, "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d", new DateTime(2026, 11, 11, 15, 0, 0, 0, DateTimeKind.Utc), "Migrations and data seeding chapters.", new DateTime(2026, 12, 15, 23, 0, 0, 0, DateTimeKind.Utc), "NotStarted", "Read EF Core documentation", 3 }
                });

            migrationBuilder.InsertData(
                table: "TodoListShares",
                columns: new[] { "TodoListId", "UserId", "Role" },
                values: new object[,]
                {
                    { 1, "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d", "Editor" },
                    { 2, "3f1e2d4c-5b6a-4798-8a1b-c2d3e4f5a6b7", "Viewer" },
                    { 3, "7c9e6679-7425-40de-944b-e07fc1f90ae7", "Viewer" }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "AuthorId", "CreatedDate", "TaskId", "Text" },
                values: new object[,]
                {
                    { 1, "7c9e6679-7425-40de-944b-e07fc1f90ae7", new DateTime(2026, 11, 3, 11, 0, 0, 0, DateTimeKind.Utc), 1, "Sales data for October is still missing." },
                    { 2, "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d", new DateTime(2026, 11, 4, 14, 0, 0, 0, DateTimeKind.Utc), 1, "I can help with the charts." },
                    { 3, "7c9e6679-7425-40de-944b-e07fc1f90ae7", new DateTime(2026, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), 3, "Don't forget the oat milk." },
                    { 4, "9b2d4c3e-1f5a-4b8c-9d7e-2a6f8e1c3b5d", new DateTime(2026, 11, 15, 16, 0, 0, 0, DateTimeKind.Utc), 5, "Migration is created, seed is next." }
                });

            migrationBuilder.InsertData(
                table: "TaskTags",
                columns: new[] { "TagId", "TaskId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 3, 4 },
                    { 1, 5 },
                    { 4, 5 },
                    { 4, 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TaskId",
                table: "Comments",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                table: "Tags",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssigneeId",
                table: "Tasks",
                column: "AssigneeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TodoListId",
                table: "Tasks",
                column: "TodoListId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskTags_TagId",
                table: "TaskTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoLists_OwnerId",
                table: "TodoLists",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoListShares_UserId",
                table: "TodoListShares",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "TaskTags");

            migrationBuilder.DropTable(
                name: "TodoListShares");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "TodoLists");
        }
    }
}
