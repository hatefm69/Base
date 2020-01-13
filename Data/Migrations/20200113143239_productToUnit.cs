using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class productToUnit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductBases_ProductUnits_UnitId",
                table: "ProductBases");

            migrationBuilder.DropIndex(
                name: "IX_ProductBases_UnitId",
                table: "ProductBases");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_AccountBank_ID",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "ProductBases");

            migrationBuilder.AddColumn<int>(
                name: "Unit_Id",
                table: "ProductBases",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "AccountBank_ID",
                table: "AspNetUsers",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.CreateIndex(
                name: "IX_ProductBases_Unit_Id",
                table: "ProductBases",
                column: "Unit_Id");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_AccountBank_ID",
                table: "AspNetUsers",
                column: "AccountBank_ID",
                unique: true,
                filter: "[AccountBank_ID] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBases_ProductUnits_Unit_Id",
                table: "ProductBases",
                column: "Unit_Id",
                principalTable: "ProductUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductBases_ProductUnits_Unit_Id",
                table: "ProductBases");

            migrationBuilder.DropIndex(
                name: "IX_ProductBases_Unit_Id",
                table: "ProductBases");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_AccountBank_ID",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Unit_Id",
                table: "ProductBases");

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "ProductBases",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AccountBank_ID",
                table: "AspNetUsers",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductBases_UnitId",
                table: "ProductBases",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_AccountBank_ID",
                table: "AspNetUsers",
                column: "AccountBank_ID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBases_ProductUnits_UnitId",
                table: "ProductBases",
                column: "UnitId",
                principalTable: "ProductUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
