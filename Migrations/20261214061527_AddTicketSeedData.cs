using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupportTickets.Migrations
{
    public partial class AddTicketSeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[]
                {
                    "Id", "Topic", "Priority", "ExecutorId", "Start", "End"
                },
                values: new object[,]
                {
                    {
                        1,
                        "Настройка компьютера",
                        "Normal",
                        1,
                        new DateTime(2026, 12, 15, 9, 0, 0, DateTimeKind.Utc),
                        new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc)
                    },
                    {
                        2,
                        "Проверка сетевого оборудования",
                        "High",
                        2,
                        new DateTime(2026, 12, 15, 11, 0, 0, DateTimeKind.Utc),
                        new DateTime(2026, 12, 15, 12, 30, 0, DateTimeKind.Utc)
                    }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2 });
        }
    }
}