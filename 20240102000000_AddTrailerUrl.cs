using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TopMovies.Migrations
{
    /// <inheritdoc />
    public partial class AddTrailerUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add new column (nullable so existing rows are unaffected)
            migrationBuilder.AddColumn<string>(
                name: "TrailerUrl",
                table: "Movies",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            // Patch seed rows with YouTube trailer links
            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 1,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=6hB3S9bIaco");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 2,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=sY1S34973zA");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 3,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=EXeTwQWrcwY");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 4,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=gG22XNhtnoY");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 5,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=bLvqoHBptjg");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 6,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=YoHD9XEInc0");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 7,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=vKQi3bBA1y8");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 8,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=zSWdZVtXT7E");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 9,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=a1HKoRc_tDw");

            migrationBuilder.UpdateData(table: "Movies", keyColumn: "Id", keyValue: 10,
                column: "TrailerUrl", value: "https://www.youtube.com/watch?v=qtRKdVHc-cE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "TrailerUrl", table: "Movies");
        }
    }
}
