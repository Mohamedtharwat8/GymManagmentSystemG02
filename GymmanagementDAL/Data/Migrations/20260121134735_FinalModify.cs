using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymmanagementDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class FinalModify : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberSessions_Members_MemberId",
                table: "MemberSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberSessions_Sessions_SessionId",
                table: "MemberSessions");

            migrationBuilder.AlterColumn<int>(
                name: "SessionId",
                table: "MemberSessions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MemberId",
                table: "MemberSessions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_MemberSessions_Member_Id",
                table: "MemberSessions",
                column: "Member_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberSessions_Members_MemberId",
                table: "MemberSessions",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberSessions_Members_Member_Id",
                table: "MemberSessions",
                column: "Member_Id",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberSessions_Sessions_SessionId",
                table: "MemberSessions",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberSessions_Sessions_Session_Id",
                table: "MemberSessions",
                column: "Session_Id",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberSessions_Members_MemberId",
                table: "MemberSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberSessions_Members_Member_Id",
                table: "MemberSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberSessions_Sessions_SessionId",
                table: "MemberSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberSessions_Sessions_Session_Id",
                table: "MemberSessions");

            migrationBuilder.DropIndex(
                name: "IX_MemberSessions_Member_Id",
                table: "MemberSessions");

            migrationBuilder.AlterColumn<int>(
                name: "SessionId",
                table: "MemberSessions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MemberId",
                table: "MemberSessions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberSessions_Members_MemberId",
                table: "MemberSessions",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberSessions_Sessions_SessionId",
                table: "MemberSessions",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
