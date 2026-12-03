using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Beerly.Migrations
{
    /// <inheritdoc />
    public partial class RenameModerationStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Breweries SET Status = 'Verified' WHERE Status = 'Approved'");
            migrationBuilder.Sql("UPDATE Breweries SET Status = 'Unverified' WHERE Status = 'Pending'");
            migrationBuilder.Sql("UPDATE Breweries SET Status = 'Hidden' WHERE Status = 'Rejected'");
            migrationBuilder.Sql("UPDATE BeerStyles SET Status = 'Verified' WHERE Status = 'Approved'");
            migrationBuilder.Sql("UPDATE BeerStyles SET Status = 'Unverified' WHERE Status = 'Pending'");
            migrationBuilder.Sql("UPDATE BeerStyles SET Status = 'Hidden' WHERE Status = 'Rejected'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Breweries SET Status = 'Approved' WHERE Status = 'Verified'");
            migrationBuilder.Sql("UPDATE Breweries SET Status = 'Pending' WHERE Status = 'Unverified'");
            migrationBuilder.Sql("UPDATE Breweries SET Status = 'Rejected' WHERE Status = 'Hidden'");
            migrationBuilder.Sql("UPDATE BeerStyles SET Status = 'Approved' WHERE Status = 'Verified'");
            migrationBuilder.Sql("UPDATE BeerStyles SET Status = 'Pending' WHERE Status = 'Unverified'");
            migrationBuilder.Sql("UPDATE BeerStyles SET Status = 'Rejected' WHERE Status = 'Hidden'");
        }
    }
}