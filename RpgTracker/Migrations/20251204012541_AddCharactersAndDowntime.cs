using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RpgTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddCharactersAndDowntime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "users",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "characters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Class = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    House = table.Column<string>(type: "text", nullable: true),
                    Experience = table.Column<int>(type: "integer", nullable: false),
                    Gold = table.Column<decimal>(type: "numeric", nullable: false),
                    ExternalSheetUrl = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_characters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_characters_campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_characters_users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "downtime_activity_types",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RulesJson = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_downtime_activity_types", x => x.Id);
                    table.ForeignKey(
                        name: "FK_downtime_activity_types_campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "downtime_periods",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BaseHoursPerCharacter = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_downtime_periods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_downtime_periods_campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "downtime_activities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    DowntimePeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    DowntimeActivityTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    DurationHours = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    RollResult = table.Column<int>(type: "integer", nullable: true),
                    OutcomeSummary = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_downtime_activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_downtime_activities_characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_downtime_activities_downtime_activity_types_DowntimeActivit~",
                        column: x => x.DowntimeActivityTypeId,
                        principalTable: "downtime_activity_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_downtime_activities_downtime_periods_DowntimePeriodId",
                        column: x => x.DowntimePeriodId,
                        principalTable: "downtime_periods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_characters_CampaignId",
                table: "characters",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_characters_OwnerUserId",
                table: "characters",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_downtime_activities_CharacterId",
                table: "downtime_activities",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_downtime_activities_DowntimeActivityTypeId",
                table: "downtime_activities",
                column: "DowntimeActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_downtime_activities_DowntimePeriodId",
                table: "downtime_activities",
                column: "DowntimePeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_downtime_activity_types_CampaignId",
                table: "downtime_activity_types",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_downtime_periods_CampaignId",
                table: "downtime_periods",
                column: "CampaignId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "downtime_activities");

            migrationBuilder.DropTable(
                name: "characters");

            migrationBuilder.DropTable(
                name: "downtime_activity_types");

            migrationBuilder.DropTable(
                name: "downtime_periods");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);
        }
    }
}
