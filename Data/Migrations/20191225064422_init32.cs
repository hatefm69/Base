using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class init32 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "CommisionTransactions",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CommisionTransactions_UserId",
                table: "CommisionTransactions",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommisionTransactions_AspNetUsers_UserId",
                table: "CommisionTransactions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommisionTransactions_AspNetUsers_UserId",
                table: "CommisionTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CommisionTransactions_UserId",
                table: "CommisionTransactions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CommisionTransactions");
        }
    }
}
