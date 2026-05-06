using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RockMusicAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Genre = table.Column<string>(type: "TEXT", nullable: false),
                    FormedYear = table.Column<int>(type: "INTEGER", nullable: false),
                    Country = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bands", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Bands",
                columns: new[] { "Id", "Country", "FormedYear", "Genre", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "UK", 1968, "Classic Rock", false, "Led Zeppelin" },
                    { 2, "USA", 1981, "Heavy Metal", true, "Metallica" },
                    { 3, "UK", 1968, "Heavy Metal", false, "Black Sabbath" },
                    { 4, "USA", 1987, "Grunge", false, "Nirvana" },
                    { 5, "Australia", 1973, "Hard Rock", true, "AC/DC" },
                    { 6, "UK", 1962, "Rock", true, "The Rolling Stones" },
                    { 7, "UK", 1965, "Progressive Rock", false, "Pink Floyd" },
                    { 8, "UK", 1970, "Rock", true, "Queen" },
                    { 9, "USA", 1985, "Hard Rock", true, "Guns N' Roses" },
                    { 10, "UK", 1985, "Alternative Rock", true, "Radiohead" },
                    { 11, "UK", 1964, "Classic Rock", true, "The Who" },
                    { 12, "USA", 1990, "Grunge", true, "Pearl Jam" },
                    { 13, "UK", 1975, "Heavy Metal", true, "Iron Maiden" },
                    { 14, "USA", 1965, "Psychedelic Rock", false, "The Doors" },
                    { 15, "USA", 1994, "Alternative Rock", true, "Foo Fighters" },
                    { 16, "UK", 1967, "Soft Rock", false, "Fleetwood Mac" },
                    { 17, "UK", 1968, "Hard Rock", true, "Deep Purple" },
                    { 18, "UK", 2002, "Indie Rock", true, "Arctic Monkeys" },
                    { 19, "USA", 1984, "Grunge", false, "Soundgarden" },
                    { 20, "UK", 1976, "Punk Rock", false, "The Clash" },
                    { 21, "USA", 1996, "Nu Metal", true, "Linkin Park" },
                    { 22, "Canada", 1968, "Progressive Rock", false, "Rush" },
                    { 23, "UK", 1978, "Gothic Rock", true, "The Cure" },
                    { 24, "USA", 1972, "Hard Rock", false, "Van Halen" },
                    { 25, "USA", 1983, "Funk Rock", true, "Red Hot Chili Peppers" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bands");
        }
    }
}
