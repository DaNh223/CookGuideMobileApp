using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CookGuideAPI.Migrations
{
    /// <inheritdoc />
    public partial class CookGuideMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    IDAccount = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.IDAccount);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    IDUser = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IDAccount = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.IDUser);
                    table.ForeignKey(
                        name: "FK_Users_Accounts_IDAccount",
                        column: x => x.IDAccount,
                        principalTable: "Accounts",
                        principalColumn: "IDAccount");
                });

            migrationBuilder.CreateTable(
                name: "Dishes",
                columns: table => new
                {
                    IDDishes = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameDishes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Steps = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Materials = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IDUser = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dishes", x => x.IDDishes);
                    table.ForeignKey(
                        name: "FK_Dishes_Users_IDUser",
                        column: x => x.IDUser,
                        principalTable: "Users",
                        principalColumn: "IDUser");
                });

            migrationBuilder.CreateTable(
                name: "Wishlists",
                columns: table => new
                {
                    IDWishlist = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDUser = table.Column<int>(type: "int", nullable: true),
                    IDDishes = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wishlists", x => x.IDWishlist);
                    table.ForeignKey(
                        name: "FK_Wishlists_Dishes_IDDishes",
                        column: x => x.IDDishes,
                        principalTable: "Dishes",
                        principalColumn: "IDDishes");
                    table.ForeignKey(
                        name: "FK_Wishlists_Users_IDUser",
                        column: x => x.IDUser,
                        principalTable: "Users",
                        principalColumn: "IDUser");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_IDUser",
                table: "Dishes",
                column: "IDUser");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IDAccount",
                table: "Users",
                column: "IDAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_IDDishes",
                table: "Wishlists",
                column: "IDDishes");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_IDUser",
                table: "Wishlists",
                column: "IDUser");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Wishlists");

            migrationBuilder.DropTable(
                name: "Dishes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Accounts");
        }
    }
}
