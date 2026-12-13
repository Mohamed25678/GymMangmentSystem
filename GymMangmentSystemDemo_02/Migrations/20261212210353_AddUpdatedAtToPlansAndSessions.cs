
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangmentSystemDemo_02.Migrations
{
    public partial class AddUpdatedAtToPlansAndSessions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdtaedAt",
                table: "Plans",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdtaedAt",
                table: "Sessions",
                newName: "UpdatedAt");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Plans",
                newName: "UpdtaedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Sessions",
                newName: "UpdtaedAt");
        }
    }
}
