using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class RoleSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3b1d724b-563e-44df-aea3-45755dce1e53", "6e9c25ff-9a39-471f-a887-9513714a0a07", "Librarian", "LIBRARIAN" },
                    { "67002d5d-791e-4db8-8c50-5066863fe3b7", "69481146-d760-45ad-bff2-6699873142a5", "Member", "MEMBER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3b1d724b-563e-44df-aea3-45755dce1e53");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "67002d5d-791e-4db8-8c50-5066863fe3b7");
        }
    }
}
