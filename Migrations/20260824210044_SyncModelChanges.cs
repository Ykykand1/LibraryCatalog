using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryCatalog.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FavouriteBooks_AspNetUsers_AplplicationUserId",
                table: "FavouriteBooks");

            migrationBuilder.RenameColumn(
                name: "AplplicationUserId",
                table: "FavouriteBooks",
                newName: "ApplicationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_FavouriteBooks_AplplicationUserId",
                table: "FavouriteBooks",
                newName: "IX_FavouriteBooks_ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_FavouriteBooks_AspNetUsers_ApplicationUserId",
                table: "FavouriteBooks",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FavouriteBooks_AspNetUsers_ApplicationUserId",
                table: "FavouriteBooks");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserId",
                table: "FavouriteBooks",
                newName: "AplplicationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_FavouriteBooks_ApplicationUserId",
                table: "FavouriteBooks",
                newName: "IX_FavouriteBooks_AplplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_FavouriteBooks_AspNetUsers_AplplicationUserId",
                table: "FavouriteBooks",
                column: "AplplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
