using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Web_Server_Application_Final_Project.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePlayedGames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Genre", "Platform", "Title" },
                values: new object[] { "An action roguelike inspired by Greek mythology.", "Action roguelike", "Not specified", "Hades" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Genre", "Platform", "Title" },
                values: new object[] { "An action-adventure game set in a hand-drawn world.", "Metroidvania / action-adventure", "Not specified", "Hollow Knight: Silksong" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Genre", "Platform", "Title" },
                values: new object[] { "A sandbox game focused on building, exploration, and survival.", "Sandbox / survival", "Not specified", "Minecraft" });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "Description", "Genre", "Platform", "Title" },
                values: new object[,]
                {
                    { 4, "A team-based tactical shooter featuring agents with unique abilities.", "Tactical shooter", "Not specified", "VALORANT" },
                    { 5, "An open-world role-playing game set in Night City.", "Action role-playing", "Not specified", "Cyberpunk 2077" },
                    { 6, "A story-driven adventure following a group of high school friends.", "Narrative adventure", "Not specified", "Until Then" },
                    { 7, "An exploration-focused action-adventure set in Hallownest.", "Metroidvania / action-adventure", "Not specified", "Hollow Knight" },
                    { 8, "A competitive sports game combining soccer and rocket-powered cars.", "Sports / vehicular soccer", "Not specified", "Rocket League" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Genre", "Platform", "Title" },
                values: new object[] { "Example entry: build, explore, and create in a block-based world.", "Sandbox", "PC and consoles", "Minecraft" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Genre", "Platform", "Title" },
                values: new object[] { "Example entry: grow a farm, meet characters, and explore at your own pace.", "Simulation and role-playing", "PC, consoles, and mobile", "Stardew Valley" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Genre", "Platform", "Title" },
                values: new object[] { "Example entry: race and explore in an open-world driving game.", "Racing", "PC and Xbox", "Forza Horizon 5" });
        }
    }
}
