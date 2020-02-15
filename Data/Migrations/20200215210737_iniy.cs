using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class iniy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InvoiceDS_TransAction_Id",
                table: "InvoiceDS");

            migrationBuilder.AlterColumn<int>(
                name: "TransAction_Id",
                table: "InvoiceDS",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDS_TransAction_Id",
                table: "InvoiceDS",
                column: "TransAction_Id",
                unique: true,
                filter: "[TransAction_Id] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InvoiceDS_TransAction_Id",
                table: "InvoiceDS");

            migrationBuilder.AlterColumn<int>(
                name: "TransAction_Id",
                table: "InvoiceDS",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDS_TransAction_Id",
                table: "InvoiceDS",
                column: "TransAction_Id",
                unique: true);
        }
    }
}
