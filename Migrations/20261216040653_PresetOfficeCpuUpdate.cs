using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PcPartsProduction.Migrations
{
    /// <inheritdoc />
    public partial class PresetOfficeCpuUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "BaseCost", "ComponentTypeId", "DefectRate", "IsActual", "Name", "Status", "StockQuantity" },
                values: new object[] { 5, 17000m, 1, 0.03m, true, "Intel Core i5-12400K", "В производстве", 15 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
