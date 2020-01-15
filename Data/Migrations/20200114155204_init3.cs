using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class init3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commissions_ProductBases_ProductId",
                table: "Commissions");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Invoices_InvoiceId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_PreInvoices_PreinvoiceId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_StateSales_Invoices_Invoice_Id",
                table: "StateSales");

            migrationBuilder.DropForeignKey(
                name: "FK_StateSales_PreInvoices_PreInvoice_Id",
                table: "StateSales");

            migrationBuilder.DropIndex(
                name: "IX_StateSales_Invoice_Id",
                table: "StateSales");

            migrationBuilder.DropIndex(
                name: "IX_StateSales_PreInvoice_Id",
                table: "StateSales");

            migrationBuilder.DropIndex(
                name: "IX_Commissions_ProductId",
                table: "Commissions");

            migrationBuilder.DropColumn(
                name: "Invoice_Id",
                table: "StateSales");

            migrationBuilder.DropColumn(
                name: "PreInvoice_Id",
                table: "StateSales");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "Commissions");

            migrationBuilder.RenameColumn(
                name: "PreinvoiceId",
                table: "Products",
                newName: "Preinvoice_Id");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                table: "Products",
                newName: "Invoice_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Products_PreinvoiceId",
                table: "Products",
                newName: "IX_Products_Preinvoice_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Products_InvoiceId",
                table: "Products",
                newName: "IX_Products_Invoice_Id");

            migrationBuilder.AddColumn<int>(
                name: "Product_Id",
                table: "ProductBundles",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Commission_Id",
                table: "ProductBases",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "State_Id",
                table: "PreInvoices",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "State_Id",
                table: "Invoices",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Product_Id",
                table: "Commissions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PreInvoices_State_Id",
                table: "PreInvoices",
                column: "State_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_State_Id",
                table: "Invoices",
                column: "State_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_Product_Id",
                table: "Commissions",
                column: "Product_Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Commissions_ProductBases_Product_Id",
                table: "Commissions",
                column: "Product_Id",
                principalTable: "ProductBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_StateSales_State_Id",
                table: "Invoices",
                column: "State_Id",
                principalTable: "StateSales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreInvoices_StateSales_State_Id",
                table: "PreInvoices",
                column: "State_Id",
                principalTable: "StateSales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Invoices_Invoice_Id",
                table: "Products",
                column: "Invoice_Id",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_PreInvoices_Preinvoice_Id",
                table: "Products",
                column: "Preinvoice_Id",
                principalTable: "PreInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commissions_ProductBases_Product_Id",
                table: "Commissions");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_StateSales_State_Id",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_PreInvoices_StateSales_State_Id",
                table: "PreInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Invoices_Invoice_Id",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_PreInvoices_Preinvoice_Id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_PreInvoices_State_Id",
                table: "PreInvoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_State_Id",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Commissions_Product_Id",
                table: "Commissions");

            migrationBuilder.DropColumn(
                name: "Product_Id",
                table: "ProductBundles");

            migrationBuilder.DropColumn(
                name: "Commission_Id",
                table: "ProductBases");

            migrationBuilder.DropColumn(
                name: "State_Id",
                table: "PreInvoices");

            migrationBuilder.DropColumn(
                name: "State_Id",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "Product_Id",
                table: "Commissions");

            migrationBuilder.RenameColumn(
                name: "Preinvoice_Id",
                table: "Products",
                newName: "PreinvoiceId");

            migrationBuilder.RenameColumn(
                name: "Invoice_Id",
                table: "Products",
                newName: "InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Products_Preinvoice_Id",
                table: "Products",
                newName: "IX_Products_PreinvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Products_Invoice_Id",
                table: "Products",
                newName: "IX_Products_InvoiceId");

            migrationBuilder.AddColumn<int>(
                name: "Invoice_Id",
                table: "StateSales",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PreInvoice_Id",
                table: "StateSales",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "Commissions",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StateSales_Invoice_Id",
                table: "StateSales",
                column: "Invoice_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StateSales_PreInvoice_Id",
                table: "StateSales",
                column: "PreInvoice_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_ProductId",
                table: "Commissions",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Commissions_ProductBases_ProductId",
                table: "Commissions",
                column: "ProductId",
                principalTable: "ProductBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Invoices_InvoiceId",
                table: "Products",
                column: "InvoiceId",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_PreInvoices_PreinvoiceId",
                table: "Products",
                column: "PreinvoiceId",
                principalTable: "PreInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StateSales_Invoices_Invoice_Id",
                table: "StateSales",
                column: "Invoice_Id",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StateSales_PreInvoices_PreInvoice_Id",
                table: "StateSales",
                column: "PreInvoice_Id",
                principalTable: "PreInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
