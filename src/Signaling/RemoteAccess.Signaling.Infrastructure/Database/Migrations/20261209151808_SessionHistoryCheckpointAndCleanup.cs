using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RemoteAccess.Signaling.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class SessionHistoryCheckpointAndCleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SessionHistoryCheckpoints",
                columns: table => new
                {
                    StreamKey = table.Column<string>(type: "text", nullable: false),
                    Position = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionHistoryCheckpoints", x => x.StreamKey);
                });

            migrationBuilder.CreateTable(
                name: "SessionSnapshotCleanups",
                columns: table => new
                {
                    StreamKey = table.Column<string>(type: "text", nullable: false),
                    Position = table.Column<string>(type: "text", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionSnapshotCleanups", x => new { x.StreamKey, x.Position });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SessionHistoryCheckpoints");

            migrationBuilder.DropTable(
                name: "SessionSnapshotCleanups");
        }
    }
}
