using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoApp.Migrations
{
    /// <inheritdoc />
    public partial class Users : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TodoItemRoot",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TodoItemRootId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoItemRoot", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TodoItemRoot_TodoItemRoot_TodoItemRootId",
                        column: x => x.TodoItemRootId,
                        principalTable: "TodoItemRoot",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TodoItemRoot_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TodoItemRootOrder",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TodoItemRootId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoItemRootOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TodoItemRootOrder_TodoItemRootOrder_ParentOrderId",
                        column: x => x.ParentOrderId,
                        principalTable: "TodoItemRootOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TodoItemRootOrder_TodoItemRoot_TodoItemRootId",
                        column: x => x.TodoItemRootId,
                        principalTable: "TodoItemRoot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TodoItemRootOrder_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TodoItemRoot_TodoItemRootId",
                table: "TodoItemRoot",
                column: "TodoItemRootId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoItemRoot_UserId",
                table: "TodoItemRoot",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoItemRootOrder_ParentOrderId",
                table: "TodoItemRootOrder",
                column: "ParentOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoItemRootOrder_TodoItemRootId",
                table: "TodoItemRootOrder",
                column: "TodoItemRootId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoItemRootOrder_UserId",
                table: "TodoItemRootOrder",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TodoItemRootOrder");

            migrationBuilder.DropTable(
                name: "TodoItemRoot");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
