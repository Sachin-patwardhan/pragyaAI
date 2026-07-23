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
                Provider = table.Column<int>(nullable: false),
                AuthenticationType = table.Column<int>(nullable: false),
                ConnectionString = table.Column<string>(maxLength: 4000, nullable: true),
                Description = table.Column<string>(maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataSources", x => x.Id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DataSources");
    }
}
