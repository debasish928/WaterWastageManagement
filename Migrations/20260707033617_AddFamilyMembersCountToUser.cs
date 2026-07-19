using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaterWastageManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddFamilyMembersCountToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FamilyMembersCount",
                table: "TblUser",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FamilyMembersCount",
                table: "TblUser");
        }
    }
}
