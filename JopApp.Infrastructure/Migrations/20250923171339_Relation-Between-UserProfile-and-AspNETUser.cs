using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JopApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RelationBetweenUserProfileandAspNETUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "userId",
                table: "UserProfile",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfile_userId",
                table: "UserProfile",
                column: "userId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfile_AspNetUsers_userId",
                table: "UserProfile",
                column: "userId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProfile_AspNetUsers_userId",
                table: "UserProfile");

            migrationBuilder.DropIndex(
                name: "IX_UserProfile_userId",
                table: "UserProfile");

            migrationBuilder.DropColumn(
                name: "userId",
                table: "UserProfile");
        }
    }
}
