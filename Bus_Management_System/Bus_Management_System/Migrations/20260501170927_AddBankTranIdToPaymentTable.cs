using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bus_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class AddBankTranIdToPaymentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankTranId",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankTranId",
                table: "Payments");
        }
    }
}
