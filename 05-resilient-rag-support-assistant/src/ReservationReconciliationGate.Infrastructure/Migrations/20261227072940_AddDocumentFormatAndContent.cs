using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReservationReconciliationGate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentFormatAndContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Channel",
                table: "ReservationDocuments",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Format",
                table: "ReservationDocuments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte[]>(
                name: "RawContent",
                table: "ReservationDocuments",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Channel",
                table: "ReservationDocuments");

            migrationBuilder.DropColumn(
                name: "Format",
                table: "ReservationDocuments");

            migrationBuilder.DropColumn(
                name: "RawContent",
                table: "ReservationDocuments");
        }
    }
}
