using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinGuard.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAiAuditFieldsToTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiAnalysisDetails",
                table: "Transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AuditStatus",
                table: "Transactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RiskScore",
                table: "Transactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiAnalysisDetails",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "AuditStatus",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "RiskScore",
                table: "Transactions");
        }
    }
}
