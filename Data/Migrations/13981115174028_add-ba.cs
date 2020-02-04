using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class addba : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Branch_Code",
                table: "Branches",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Branch_Code",
                table: "Branches");
        }
    }
}
