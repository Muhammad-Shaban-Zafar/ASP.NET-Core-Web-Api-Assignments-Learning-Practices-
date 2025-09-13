using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthenticationAndAuthorization.Migrations
{
    /// <inheritdoc />
    public partial class UpdateApplicationUserEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRealCustomer",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRealCustomer",
                table: "AspNetUsers");
        }
    }
}
