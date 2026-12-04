using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web_Server_Application_Final_Project.Migrations
{
    /// <inheritdoc />
    public partial class AddGameLibraryDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Games",
                newName: "Review");

            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "Games",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "Games",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Not specified");

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "Games",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Games",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Played");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { false, "PC", 5, "Every run adds to the story, so even losing feels like progress.", "Completed" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { true, "PC", 5, "Beautiful, demanding, and full of secrets, with memorable art and music.", "Played" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { false, "Not specified", null, "A creative sandbox I return to whenever I want to build something.", "Played" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { false, "PC", null, "Teamwork and tension in each round reward communication as much as aim.", "Played" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { false, "Not specified", null, "An open-world story set in Night City with memorable characters and choices.", "Played" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { false, "Not specified", null, "An emotional, narrative-focused story that stays with you after the credits.", "Played" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { false, "Not specified", null, "Atmospheric exploration and challenging bosses reward patience.", "Played" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "IsFeatured", "Platform", "Rating", "Review", "Status" },
                values: new object[] { false, "Not specified", null, "Quick, energetic soccer with rocket-powered cars, fun with friends.", "Played" });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[] { 9, "Action-adventure" });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "GenreId", "IsFeatured", "Platform", "Rating", "Review", "Status", "Title" },
                values: new object[] { 9, 9, false, "Not specified", null, "Its open world and flexible mechanics make every session feel different.", "Currently playing", "The Legend of Zelda: Breath of the Wild" });

            migrationBuilder.CreateIndex(
                name: "IX_Games_IsFeatured",
                table: "Games",
                column: "IsFeatured",
                unique: true,
                filter: "[IsFeatured] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Games_Title",
                table: "Games",
                column: "Title",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Games_Rating",
                table: "Games",
                sql: "[Rating] IS NULL OR ([Rating] >= 1 AND [Rating] <= 5)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Games_IsFeatured",
                table: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Games_Title",
                table: "Games");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Games_Rating",
                table: "Games");

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "Games");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "Games");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Games");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Games");

            migrationBuilder.RenameColumn(
                name: "Review",
                table: "Games",
                newName: "Description");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "An action roguelike inspired by Greek mythology.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "An action-adventure game set in a hand-drawn world.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "A sandbox game focused on building, exploration, and survival.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "A team-based tactical shooter featuring agents with unique abilities.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "An open-world role-playing game set in Night City.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "A story-driven adventure following a group of high school friends.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "An exploration-focused action-adventure set in Hallownest.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "A competitive sports game combining soccer and rocket-powered cars.");
        }
    }
}
