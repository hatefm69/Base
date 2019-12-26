using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class addsalcust_sitouser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Salcust_Si",
                table: "AspNetUsers",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Salcust_Si",
                table: "AspNetUsers");
        }
    }
}
