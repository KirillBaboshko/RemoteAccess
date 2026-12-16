using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RemoteAccess.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class DeviceAgentCredentials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "AgentKeyHash",
                table: "Devices",
                type: "bytea",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AgentVersion",
                table: "Devices",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "RegistrationId",
                table: "Devices",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_OwnerId_RegistrationId",
                table: "Devices",
                columns: new[] { "OwnerId", "RegistrationId" },
                unique: true,
                filter: "\"RegistrationId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Devices_OwnerId_RegistrationId",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "AgentKeyHash",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "AgentVersion",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "RegistrationId",
                table: "Devices");
        }
    }
}
