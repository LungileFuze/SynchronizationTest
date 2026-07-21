using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FleetManagement.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSyncEmployeeLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SyncDate",
                table: "SyncEmployeeLogs",
                newName: "SyncStarted");

            migrationBuilder.RenameColumn(
                name: "Success",
                table: "SyncEmployeeLogs",
                newName: "IsSuccessful");

            migrationBuilder.RenameColumn(
                name: "RecordsUpdated",
                table: "SyncEmployeeLogs",
                newName: "Updated");

            migrationBuilder.RenameColumn(
                name: "RecordsInserted",
                table: "SyncEmployeeLogs",
                newName: "Inserted");

            migrationBuilder.RenameColumn(
                name: "RecordsInactivated",
                table: "SyncEmployeeLogs",
                newName: "Inactivated");

            migrationBuilder.AddColumn<DateTime>(
                name: "SyncCompleted",
                table: "SyncEmployeeLogs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncCompleted",
                table: "SyncEmployeeLogs");

            migrationBuilder.RenameColumn(
                name: "Updated",
                table: "SyncEmployeeLogs",
                newName: "RecordsUpdated");

            migrationBuilder.RenameColumn(
                name: "SyncStarted",
                table: "SyncEmployeeLogs",
                newName: "SyncDate");

            migrationBuilder.RenameColumn(
                name: "IsSuccessful",
                table: "SyncEmployeeLogs",
                newName: "Success");

            migrationBuilder.RenameColumn(
                name: "Inserted",
                table: "SyncEmployeeLogs",
                newName: "RecordsInserted");

            migrationBuilder.RenameColumn(
                name: "Inactivated",
                table: "SyncEmployeeLogs",
                newName: "RecordsInactivated");
        }
    }
}
