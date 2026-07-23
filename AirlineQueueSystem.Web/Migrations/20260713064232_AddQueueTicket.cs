using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AirlineQueueSystem.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddQueueTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QueueTickets_ServiceTypes_ServiceTypeId",
                table: "QueueTickets");

            migrationBuilder.DropIndex(
                name: "IX_QueueTickets_ServiceTypeId",
                table: "QueueTickets");

            migrationBuilder.AddColumn<string>(
                name: "PassengerId",
                table: "QueueTickets",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "QueuePosition",
                table: "QueueTickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ServedAt",
                table: "QueueTickets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceType",
                table: "QueueTickets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_QueueTickets_PassengerId",
                table: "QueueTickets",
                column: "PassengerId");

            migrationBuilder.AddForeignKey(
                name: "FK_QueueTickets_AspNetUsers_PassengerId",
                table: "QueueTickets",
                column: "PassengerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QueueTickets_AspNetUsers_PassengerId",
                table: "QueueTickets");

            migrationBuilder.DropIndex(
                name: "IX_QueueTickets_PassengerId",
                table: "QueueTickets");

            migrationBuilder.DropColumn(
                name: "PassengerId",
                table: "QueueTickets");

            migrationBuilder.DropColumn(
                name: "QueuePosition",
                table: "QueueTickets");

            migrationBuilder.DropColumn(
                name: "ServedAt",
                table: "QueueTickets");

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "QueueTickets");

            migrationBuilder.CreateIndex(
                name: "IX_QueueTickets_ServiceTypeId",
                table: "QueueTickets",
                column: "ServiceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_QueueTickets_ServiceTypes_ServiceTypeId",
                table: "QueueTickets",
                column: "ServiceTypeId",
                principalTable: "ServiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
