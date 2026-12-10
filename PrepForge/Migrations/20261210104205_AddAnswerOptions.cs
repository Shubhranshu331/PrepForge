using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PrepForge.Migrations
{
    /// <inheritdoc />
    public partial class AddAnswerOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnswerOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    IsCorrect = table.Column<bool>(type: "INTEGER", nullable: false),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerOptions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AnswerOptions",
                columns: new[] { "Id", "IsCorrect", "QuestionId", "Text" },
                values: new object[,]
                {
                    { 1, true, 1, "int is 32-bit, long is 64-bit" },
                    { 2, false, 1, "int is 64-bit, long is 32-bit" },
                    { 3, false, 1, "They are identical" },
                    { 4, false, 1, "int stores decimals" },
                    { 5, true, 2, "One interface, many behaviours" },
                    { 6, false, 2, "Hiding private fields" },
                    { 7, false, 2, "Copying one object to another" },
                    { 8, false, 2, "Making a class sealed" },
                    { 9, true, 3, "LEFT JOIN keeps all rows from the left table" },
                    { 10, false, 3, "INNER JOIN keeps all rows from the left table" },
                    { 11, false, 3, "LEFT JOIN drops unmatched left rows" },
                    { 12, false, 3, "Both always return the same rows" }
                });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Answer",
                value: "INNER keeps only matching rows. LEFT keeps all left rows, with NULL where there is no match.");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerOptions_QuestionId",
                table: "AnswerOptions",
                column: "QuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnswerOptions");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Answer",
                value: "INNER keeps only matching rows. LEFT keeps all left rows,with NULL where there is no match.");
        }
    }
}
