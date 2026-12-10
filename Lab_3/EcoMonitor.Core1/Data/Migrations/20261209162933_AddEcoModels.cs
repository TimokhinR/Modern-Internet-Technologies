using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoMonitor.Core1.Data.Migrations;

/// <inheritdoc />
public partial class _20261209162933_AddEcoModels : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Indicators",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MinValue = table.Column<double>(type: "float", nullable: false),
                MaxValue = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Indicators", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Regions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Area = table.Column<double>(type: "float", nullable: false),
                Population = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Regions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MonitoringStations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                RegionId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MonitoringStations", x => x.Id);
                table.ForeignKey(
                    name: "FK_MonitoringStations_Regions_RegionId",
                    column: x => x.RegionId,
                    principalTable: "Regions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Sensors",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InstallationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                MonitoringStationId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sensors", x => x.Id);
                table.ForeignKey(
                    name: "FK_Sensors_MonitoringStations_MonitoringStationId",
                    column: x => x.MonitoringStationId,
                    principalTable: "MonitoringStations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Measurements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Value = table.Column<double>(type: "float", nullable: false),
                MeasuredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SensorId = table.Column<int>(type: "int", nullable: false),
                IndicatorId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Measurements", x => x.Id);
                table.ForeignKey(
                    name: "FK_Measurements_Indicators_IndicatorId",
                    column: x => x.IndicatorId,
                    principalTable: "Indicators",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Measurements_Sensors_SensorId",
                    column: x => x.SensorId,
                    principalTable: "Sensors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SensorIndicators",
            columns: table => new
            {
                IndicatorsId = table.Column<int>(type: "int", nullable: false),
                SensorsId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SensorIndicators", x => new { x.IndicatorsId, x.SensorsId });
                table.ForeignKey(
                    name: "FK_SensorIndicators_Indicators_IndicatorsId",
                    column: x => x.IndicatorsId,
                    principalTable: "Indicators",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SensorIndicators_Sensors_SensorsId",
                    column: x => x.SensorsId,
                    principalTable: "Sensors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Measurements_IndicatorId",
            table: "Measurements",
            column: "IndicatorId");

        migrationBuilder.CreateIndex(
            name: "IX_Measurements_SensorId",
            table: "Measurements",
            column: "SensorId");

        migrationBuilder.CreateIndex(
            name: "IX_MonitoringStations_RegionId",
            table: "MonitoringStations",
            column: "RegionId");

        migrationBuilder.CreateIndex(
            name: "IX_SensorIndicators_SensorsId",
            table: "SensorIndicators",
            column: "SensorsId");

        migrationBuilder.CreateIndex(
            name: "IX_Sensors_MonitoringStationId",
            table: "Sensors",
            column: "MonitoringStationId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Measurements");

        migrationBuilder.DropTable(
            name: "SensorIndicators");

        migrationBuilder.DropTable(
            name: "Indicators");

        migrationBuilder.DropTable(
            name: "Sensors");

        migrationBuilder.DropTable(
            name: "MonitoringStations");

        migrationBuilder.DropTable(
            name: "Regions");
    }
}
