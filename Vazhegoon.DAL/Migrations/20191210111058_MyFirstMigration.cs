using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Vazhegoon.DAL.Migrations
{
    public partial class MyFirstMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblUser",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    FirstName = table.Column<string>(maxLength: 64, nullable: false),
                    LastName = table.Column<string>(maxLength: 64, nullable: false),
                    Username = table.Column<string>(maxLength: 64, nullable: false),
                    Mobile = table.Column<string>(maxLength: 10, nullable: false),
                    PasswordHash = table.Column<byte[]>(nullable: false),
                    PasswordSalt = table.Column<byte[]>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblUser", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TblUser",
                columns: new[] { "Id", "FirstName", "LastName", "Mobile", "PasswordHash", "PasswordSalt", "Username" },
                values: new object[] { 1000, "مدیر", "سیستم", "9120000000", new byte[] { 132, 190, 23, 85, 92, 33, 18, 122, 101, 37, 96, 208, 182, 217, 211, 80, 56, 85, 67, 61, 225, 109, 171, 36, 190, 85, 125, 16, 126, 22, 54, 69, 225, 254, 124, 23, 51, 50, 21, 9, 99, 4, 97, 167, 117, 217, 9, 100, 118, 90, 235, 50, 71, 60, 165, 238, 200, 204, 33, 202, 245, 100, 183, 149 }, new byte[] { 229, 66, 165, 110, 142, 246, 55, 45, 100, 61, 169, 42, 6, 253, 223, 165, 244, 213, 148, 244, 172, 9, 194, 200, 239, 43, 13, 74, 232, 152, 199, 50, 166, 192, 102, 224, 218, 193, 178, 189, 81, 141, 220, 195, 113, 163, 222, 155, 9, 83, 254, 153, 255, 114, 6, 187, 39, 45, 2, 166, 199, 189, 121, 55, 34, 248, 51, 141, 41, 26, 101, 51, 50, 92, 15, 184, 194, 98, 230, 193, 90, 15, 239, 152, 25, 37, 222, 179, 239, 26, 67, 228, 250, 45, 31, 196, 32, 67, 136, 188, 110, 144, 43, 43, 197, 248, 255, 13, 46, 205, 12, 141, 105, 224, 200, 184, 35, 25, 168, 43, 222, 37, 67, 34, 13, 187, 144, 55 }, "admin" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblUser");
        }
    }
}
