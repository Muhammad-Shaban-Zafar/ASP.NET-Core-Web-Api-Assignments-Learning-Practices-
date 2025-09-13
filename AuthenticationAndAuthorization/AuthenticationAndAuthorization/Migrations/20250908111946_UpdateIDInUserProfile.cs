using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthenticationAndAuthorization.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIDInUserProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "UserProfiles",
                newName: "UserProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserProfileId",
                table: "UserProfiles",
                newName: "Id");
        }
    }
}
