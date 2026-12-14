using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlobalErp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserInstructionsAndNotificationEnrichment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Module",
                table: "NotificationMessages",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReadAtUtc",
                table: "NotificationMessages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedEntityId",
                table: "NotificationMessages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RelatedEntityType",
                table: "NotificationMessages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "NotificationMessages",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "TemplateId",
                table: "NotificationMessages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserInstructions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Module = table.Column<int>(type: "INTEGER", nullable: false),
                    InstructionType = table.Column<string>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Content = table.Column<string>(type: "TEXT", nullable: false),
                    Tags = table.Column<string>(type: "TEXT", nullable: true),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    ApplyToAiAgents = table.Column<bool>(type: "INTEGER", nullable: false),
                    LanguageCode = table.Column<string>(type: "TEXT", nullable: false),
                    EffectiveFromUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EffectiveToUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ModifiedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserInstructions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationMessages_TemplateId",
                table: "NotificationMessages",
                column: "TemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationMessages_NotificationTemplates_TemplateId",
                table: "NotificationMessages",
                column: "TemplateId",
                principalTable: "NotificationTemplates",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotificationMessages_NotificationTemplates_TemplateId",
                table: "NotificationMessages");

            migrationBuilder.DropTable(
                name: "UserInstructions");

            migrationBuilder.DropIndex(
                name: "IX_NotificationMessages_TemplateId",
                table: "NotificationMessages");

            migrationBuilder.DropColumn(
                name: "Module",
                table: "NotificationMessages");

            migrationBuilder.DropColumn(
                name: "ReadAtUtc",
                table: "NotificationMessages");

            migrationBuilder.DropColumn(
                name: "RelatedEntityId",
                table: "NotificationMessages");

            migrationBuilder.DropColumn(
                name: "RelatedEntityType",
                table: "NotificationMessages");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "NotificationMessages");

            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "NotificationMessages");
        }
    }
}
