using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyGardenPlanner2026.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261203200437_AddBackupEmailChallenges : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BackupEmailChallenges",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RequestedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                BackupFingerprint = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                CodeProtected = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastIssuedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ExpiresUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                FailedAttempts = table.Column<int>(type: "int", nullable: false),
                VerifiedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BackupEmailChallenges", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "BackupEmailChallengeSends",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                TargetEmailHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                SentAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BackupEmailChallengeSends", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BackupEmailChallenges_ExpiresUtc",
            table: "BackupEmailChallenges",
            column: "ExpiresUtc");

        migrationBuilder.CreateIndex(
            name: "IX_BackupEmailChallenges_RequestedByUserId_BackupFingerprint",
            table: "BackupEmailChallenges",
            columns: new[] { "RequestedByUserId", "BackupFingerprint" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BackupEmailChallengeSends_TargetEmailHash_SentAtUtc",
            table: "BackupEmailChallengeSends",
            columns: new[] { "TargetEmailHash", "SentAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_BackupEmailChallengeSends_UserId_SentAtUtc",
            table: "BackupEmailChallengeSends",
            columns: new[] { "UserId", "SentAtUtc" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BackupEmailChallenges");

        migrationBuilder.DropTable(
            name: "BackupEmailChallengeSends");
    }
}
