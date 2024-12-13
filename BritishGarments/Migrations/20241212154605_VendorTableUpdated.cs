using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BritishGarments.Migrations
{
    public partial class VendorTableUpdated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VendorProduct",
                table: "Vendors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VendorProduct",
                table: "Vendors");
        }
    }
}
