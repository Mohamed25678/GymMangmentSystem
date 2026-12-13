using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangmentSystemDemo_02.Migrations
{
    /// <inheritdoc />
    public partial class FixGymConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_memberShips_Members_MemberId",
                table: "memberShips");

            migrationBuilder.DropForeignKey(
                name: "FK_memberShips_Plans_PlanId",
                table: "memberShips");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_Traniers_TranierId",
                table: "Sessions");

            migrationBuilder.DropIndex(
                name: "IX_Sessions_TranierId",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "Session_CapacityCheck",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "Session_StartEndCheck",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "DurationDays_Check",
                table: "Plans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_memberShips",
                table: "memberShips");

            migrationBuilder.DropColumn(
                name: "TranierId",
                table: "Sessions");

            migrationBuilder.RenameTable(
                name: "memberShips",
                newName: "MemberShips");

            migrationBuilder.RenameColumn(
                name: "capacity",
                table: "Sessions",
                newName: "Capacity");

            migrationBuilder.RenameIndex(
                name: "IX_memberShips_PlanId",
                table: "MemberShips",
                newName: "IX_MemberShips_PlanId");

            migrationBuilder.RenameIndex(
                name: "IX_memberShips_MemberId",
                table: "MemberShips",
                newName: "IX_MemberShips_MemberId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Traniers",
                type: "varchar(11)",
                maxLength: 11,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VarChar(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Traniers",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VarChar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Sessions",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Members",
                type: "varchar(11)",
                maxLength: 11,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VarChar(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Members",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VarChar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberShips",
                table: "MemberShips",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_TrainerId",
                table: "Sessions",
                column: "TrainerId");

            migrationBuilder.AddCheckConstraint(
                name: "Session_CapacityCheck",
                table: "Sessions",
                sql: "Capacity BETWEEN 1 AND 25");

            migrationBuilder.AddCheckConstraint(
                name: "Session_StartEndCheck",
                table: "Sessions",
                sql: "EndDate > StartDate");

            migrationBuilder.AddCheckConstraint(
                name: "DurationDays_Check",
                table: "Plans",
                sql: "DurationDays Between 1 AND 365");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberShips_Members_MemberId",
                table: "MemberShips",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberShips_Plans_PlanId",
                table: "MemberShips",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_Traniers_TrainerId",
                table: "Sessions",
                column: "TrainerId",
                principalTable: "Traniers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberShips_Members_MemberId",
                table: "MemberShips");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberShips_Plans_PlanId",
                table: "MemberShips");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_Traniers_TrainerId",
                table: "Sessions");

            migrationBuilder.DropIndex(
                name: "IX_Sessions_TrainerId",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "Session_CapacityCheck",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "Session_StartEndCheck",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "DurationDays_Check",
                table: "Plans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberShips",
                table: "MemberShips");

            migrationBuilder.RenameTable(
                name: "MemberShips",
                newName: "memberShips");

            migrationBuilder.RenameColumn(
                name: "Capacity",
                table: "Sessions",
                newName: "capacity");

            migrationBuilder.RenameIndex(
                name: "IX_MemberShips_PlanId",
                table: "memberShips",
                newName: "IX_memberShips_PlanId");

            migrationBuilder.RenameIndex(
                name: "IX_MemberShips_MemberId",
                table: "memberShips",
                newName: "IX_memberShips_MemberId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Traniers",
                type: "VarChar(11)",
                maxLength: 11,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Traniers",
                type: "VarChar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Sessions",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "TranierId",
                table: "Sessions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Members",
                type: "VarChar(11)",
                maxLength: 11,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Members",
                type: "VarChar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddPrimaryKey(
                name: "PK_memberShips",
                table: "memberShips",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_TranierId",
                table: "Sessions",
                column: "TranierId");

            migrationBuilder.AddCheckConstraint(
                name: "Session_CapacityCheck",
                table: "Sessions",
                sql: "Capacity between 1 AND 25 ");

            migrationBuilder.AddCheckConstraint(
                name: "Session_StartEndCheck",
                table: "Sessions",
                sql: "EndDate>StartDate");

            migrationBuilder.AddCheckConstraint(
                name: "DurationDays_Check",
                table: "Plans",
                sql: "DurationDays Between 1 AND 356");

            migrationBuilder.AddForeignKey(
                name: "FK_memberShips_Members_MemberId",
                table: "memberShips",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_memberShips_Plans_PlanId",
                table: "memberShips",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_Traniers_TranierId",
                table: "Sessions",
                column: "TranierId",
                principalTable: "Traniers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
