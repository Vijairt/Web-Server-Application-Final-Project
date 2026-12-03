using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Web_Server_Application_Final_Project.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SomaEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Topic = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SomaEntries", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SomaEntries",
                columns: new[] { "Id", "Category", "Description", "Topic" },
                values: new object[,]
                {
                    { 1, "Theme", "SOMA explores whether a copied mind remains the same person and challenges the idea of continuous identity.", "Consciousness and identity" },
                    { 2, "Story", "The PATHOS-II AI follows a distorted mandate to preserve humanity, creating unsettling forms of life.", "The WAU" },
                    { 3, "Story", "Simon and Catherine work to launch a digital world containing scanned human minds into space.", "The ARK" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SomaEntries");
        }
    }
}
