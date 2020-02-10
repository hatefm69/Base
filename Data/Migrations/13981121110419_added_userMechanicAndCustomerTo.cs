using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class added_userMechanicAndCustomerTo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_AspNetUsers_UserMechanic_Id",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_PreInvoices_AspNetUsers_User_Id",
                table: "PreInvoices");

            migrationBuilder.DropIndex(
                name: "IX_PreInvoices_User_Id",
                table: "PreInvoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_UserMechanic_Id",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "User_Id",
                table: "PreInvoices");

            migrationBuilder.DropColumn(
                name: "UserMechanic_Id",
                table: "Invoices");

            migrationBuilder.CreateTable(
                name: "UserTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoleSales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Invoice_Id = table.Column<int>(nullable: true),
                    User_Id = table.Column<int>(nullable: false),
                    Type_Id = table.Column<int>(nullable: false),
                    PreInvoice_Id = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleSales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleSales_UserTypes_Type_Id",
                        column: x => x.Type_Id,
                        principalTable: "UserTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSales_Invoices_Type_Id",
                        column: x => x.Type_Id,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSales_PreInvoices_Type_Id",
                        column: x => x.Type_Id,
                        principalTable: "PreInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSales_AspNetUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoleSales_Type_Id",
                table: "RoleSales",
                column: "Type_Id");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSales_User_Id",
                table: "RoleSales",
                column: "User_Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoleSales");

            migrationBuilder.DropTable(
                name: "UserTypes");

            migrationBuilder.AddColumn<int>(
                name: "User_Id",
                table: "PreInvoices",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserMechanic_Id",
                table: "Invoices",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PreInvoices_User_Id",
                table: "PreInvoices",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_UserMechanic_Id",
                table: "Invoices",
                column: "UserMechanic_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_AspNetUsers_UserMechanic_Id",
                table: "Invoices",
                column: "UserMechanic_Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreInvoices_AspNetUsers_User_Id",
                table: "PreInvoices",
                column: "User_Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
