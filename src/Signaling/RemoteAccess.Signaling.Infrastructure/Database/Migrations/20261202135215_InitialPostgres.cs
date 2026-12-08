using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RemoteAccess.Signaling.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SessionHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceDeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetDeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                    AcceptedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    State = table.Column<int>(type: "integer", nullable: false),
                    EndReason = table.Column<int>(type: "integer", nullable: true),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    NegotiationState = table.Column<int>(type: "integer", nullable: false),
                    NegotiationExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SourceConnectionState = table.Column<int>(type: "integer", nullable: false),
                    TargetConnectionState = table.Column<int>(type: "integer", nullable: false),
                    ConnectionExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RecoveryExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ConnectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionHistory", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessionHistory_CreatedAt",
                table: "SessionHistory",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SessionHistory_SourceUserId",
                table: "SessionHistory",
                column: "SourceUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionHistory_TargetUserId",
                table: "SessionHistory",
                column: "TargetUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SessionHistory");
        }
    }
}
