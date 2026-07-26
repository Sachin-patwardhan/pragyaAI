using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PragyaAI.Persistence.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DataSources",
            columns: table => new
            {
                Id = table.Column<Guid>(nullable: false),
                Name = table.Column<string>(maxLength: 200, nullable: false),
                Type = table.Column<int>(nullable: false),
                AuthenticationType = table.Column<int>(nullable: false),
                IsEnabled = table.Column<bool>(nullable: false, defaultValue: true),
                ConnectionString = table.Column<string>(maxLength: 4000, nullable: true),
                Description = table.Column<string>(maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataSources", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DataSources_Name",
            table: "DataSources",
            column: "Name",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_DataSources_Name",
            table: "DataSources");

        migrationBuilder.DropTable(
            name: "DataSources");
    }
}
