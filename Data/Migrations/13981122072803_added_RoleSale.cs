using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class added_RoleSale : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoleSales_UserTypes_Type_Id",
                table: "RoleSales");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleSales_Invoices_Type_Id",
                table: "RoleSales");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleSales_PreInvoices_Type_Id",
                table: "RoleSales");

            migrationBuilder.RenameColumn(
                name: "Type_Id",
                table: "RoleSales",
                newName: "UserType_Id");

            migrationBuilder.RenameIndex(
                name: "IX_RoleSales_Type_Id",
                table: "RoleSales",
                newName: "IX_RoleSales_UserType_Id");

            migrationBuilder.AddColumn<int>(
                name: "UserType_Id",
                table: "Commissions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_UserType_Id",
                table: "Commissions",
                column: "UserType_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Commissions_UserTypes_UserType_Id",
                table: "Commissions",
                column: "UserType_Id",
                principalTable: "UserTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoleSales_UserTypes_UserType_Id",
                table: "RoleSales",
                column: "UserType_Id",
                principalTable: "UserTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoleSales_Invoices_UserType_Id",
                table: "RoleSales",
                column: "UserType_Id",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoleSales_PreInvoices_UserType_Id",
                table: "RoleSales",
                column: "UserType_Id",
                principalTable: "PreInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commissions_UserTypes_UserType_Id",
                table: "Commissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleSales_UserTypes_UserType_Id",
                table: "RoleSales");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleSales_Invoices_UserType_Id",
                table: "RoleSales");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleSales_PreInvoices_UserType_Id",
                table: "RoleSales");

            migrationBuilder.DropIndex(
                name: "IX_Commissions_UserType_Id",
                table: "Commissions");

            migrationBuilder.DropColumn(
                name: "UserType_Id",
                table: "Commissions");

            migrationBuilder.RenameColumn(
                name: "UserType_Id",
                table: "RoleSales",
                newName: "Type_Id");

            migrationBuilder.RenameIndex(
                name: "IX_RoleSales_UserType_Id",
                table: "RoleSales",
                newName: "IX_RoleSales_Type_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RoleSales_UserTypes_Type_Id",
                table: "RoleSales",
                column: "Type_Id",
                principalTable: "UserTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoleSales_Invoices_Type_Id",
                table: "RoleSales",
                column: "Type_Id",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoleSales_PreInvoices_Type_Id",
                table: "RoleSales",
                column: "Type_Id",
                principalTable: "PreInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
