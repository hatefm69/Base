uusing Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class addedcolumnExtention : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MIME",
                table: "FileTypes",
                newName: "MIME_Type");

            migrationBuilder.AddColumn<string>(
                name: "Extension",
                table: "FileTypes",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Extension",
                table: "FileTypes");

            migrationBuilder.RenameColumn(
                name: "MIME_Type",
                table: "FileTypes",
                newName: "MIME");
        }
    }
}
