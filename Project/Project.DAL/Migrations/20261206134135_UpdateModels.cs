using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Citites_RestaurantChains_RestaurantChainId",
                table: "Citites");

            migrationBuilder.DropForeignKey(
                name: "FK_Restaurants_Citites_CityId",
                table: "Restaurants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Citites",
                table: "Citites");

            migrationBuilder.RenameTable(
                name: "Citites",
                newName: "Cities");

            migrationBuilder.RenameIndex(
                name: "IX_Citites_RestaurantChainId",
                table: "Cities",
                newName: "IX_Cities_RestaurantChainId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cities",
                table: "Cities",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_RestaurantChains_RestaurantChainId",
                table: "Cities",
                column: "RestaurantChainId",
                principalTable: "RestaurantChains",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Restaurants_Cities_CityId",
                table: "Restaurants",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_RestaurantChains_RestaurantChainId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Restaurants_Cities_CityId",
                table: "Restaurants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cities",
                table: "Cities");

            migrationBuilder.RenameTable(
                name: "Cities",
                newName: "Citites");

            migrationBuilder.RenameIndex(
                name: "IX_Cities_RestaurantChainId",
                table: "Citites",
                newName: "IX_Citites_RestaurantChainId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Citites",
                table: "Citites",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Citites_RestaurantChains_RestaurantChainId",
                table: "Citites",
                column: "RestaurantChainId",
                principalTable: "RestaurantChains",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Restaurants_Citites_CityId",
                table: "Restaurants",
                column: "CityId",
                principalTable: "Citites",
                principalColumn: "Id");
        }
    }
}
