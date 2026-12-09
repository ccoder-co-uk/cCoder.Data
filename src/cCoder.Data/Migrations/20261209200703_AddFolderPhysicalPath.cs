using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cCoder.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFolderPhysicalPath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhysicalPath",
                schema: "DMS",
                table: "Folders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhysicalPath",
                schema: "DMS",
                table: "Folders");
        }
    }
}
