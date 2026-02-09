using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ACT.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Test01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountLevelCode",
                table: "AccountGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AccountGroups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsComparative",
                table: "AccountGroups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "LevelCode",
                table: "AccountGroups",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<short>(
                name: "ParentCode",
                table: "AccountGroups",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleLatin",
                table: "AccountGroups",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountLevelCode",
                table: "AccountGroups");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AccountGroups");

            migrationBuilder.DropColumn(
                name: "IsComparative",
                table: "AccountGroups");

            migrationBuilder.DropColumn(
                name: "LevelCode",
                table: "AccountGroups");

            migrationBuilder.DropColumn(
                name: "ParentCode",
                table: "AccountGroups");

            migrationBuilder.DropColumn(
                name: "TitleLatin",
                table: "AccountGroups");
        }
    }
}
