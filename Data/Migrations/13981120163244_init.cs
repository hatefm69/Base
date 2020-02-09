using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_AspNetUsers_User_Id",
                table: "Invoices");

            migrationBuilder.RenameColumn(
                name: "Mechanical_Code",
                table: "QRCodes",
                newName: "User_Id");

            migrationBuilder.RenameColumn(
                name: "User_Id",
                table: "Invoices",
                newName: "UserMechanic_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_User_Id",
                table: "Invoices",
                newName: "IX_Invoices_UserMechanic_Id");

            migrationBuilder.AddColumn<int>(
                name: "CommisionType_Id",
                table: "CommisionTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CommisionTransactions_CommisionType_Id",
                table: "CommisionTransactions",
                column: "CommisionType_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CommisionTransactions_CommisionTypes_CommisionType_Id",
                table: "CommisionTransactions",
                column: "CommisionType_Id",
                principalTable: "CommisionTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_AspNetUsers_UserMechanic_Id",
                table: "Invoices",
                column: "UserMechanic_Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommisionTransactions_CommisionTypes_CommisionType_Id",
                table: "CommisionTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_AspNetUsers_UserMechanic_Id",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_CommisionTransactions_CommisionType_Id",
                table: "CommisionTransactions");

            migrationBuilder.DropColumn(
                name: "CommisionType_Id",
                table: "CommisionTransactions");

            migrationBuilder.RenameColumn(
                name: "User_Id",
                table: "QRCodes",
                newName: "Mechanical_Code");

            migrationBuilder.RenameColumn(
                name: "UserMechanic_Id",
                table: "Invoices",
                newName: "User_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_UserMechanic_Id",
                table: "Invoices",
                newName: "IX_Invoices_User_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_AspNetUsers_User_Id",
                table: "Invoices",
                column: "User_Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
