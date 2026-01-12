using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VentaDirecta.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Seller_Email_IsActive_Unique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sellers_Email",
                table: "Sellers");

            migrationBuilder.CreateIndex(
                name: "IX_Sellers_Email_IsActive",
                table: "Sellers",
                columns: new[] { "Email", "IsActive" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sellers_Email_IsActive",
                table: "Sellers");

            migrationBuilder.CreateIndex(
                name: "IX_Sellers_Email",
                table: "Sellers",
                column: "Email",
                unique: true);
        }
    }
}
