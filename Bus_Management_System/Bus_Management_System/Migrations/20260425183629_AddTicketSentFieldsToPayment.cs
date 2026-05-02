using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bus_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketSentFieldsToPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsTicketSent",
                table: "Payments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsTicketSent",
                table: "Payments");
        }
    }
}
