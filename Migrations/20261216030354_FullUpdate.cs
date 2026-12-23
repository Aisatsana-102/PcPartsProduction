using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PcPartsProduction.Migrations
{
    /// <inheritdoc />
    public partial class FullUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionOrders_Components_ComponentId",
                table: "ProductionOrders");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "ProductionOrders",
                newName: "CustomerType");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "ProductionOrders",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "ComponentId",
                table: "ProductionOrders",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "CustomerName",
                table: "ProductionOrders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExecutorName",
                table: "ProductionOrders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PreOrderDate",
                table: "ProductionOrders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActual",
                table: "Components",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Components",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductionOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ComponentId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Components_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_ProductionOrders_ProductionOrderId",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Components",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsActual", "StockQuantity" },
                values: new object[] { true, 20 });

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "BaseCost", "ComponentTypeId", "DefectRate", "IsActual", "Name", "Status", "StockQuantity" },
                values: new object[,]
                {
                    { 2, 35000m, 2, 0.02m, true, "RTX 3060", "В производстве", 10 },
                    { 3, 9000m, 3, 0.04m, true, "Материнская плата B660", "В производстве", 15 },
                    { 4, 5000m, 4, 0.01m, true, "Оперативная память 16GB DDR4", "В производстве", 30 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ComponentId",
                table: "OrderItems",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductionOrderId",
                table: "OrderItems",
                column: "ProductionOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionOrders_Components_ComponentId",
                table: "ProductionOrders",
                column: "ComponentId",
                principalTable: "Components",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionOrders_Components_ComponentId",
                table: "ProductionOrders");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "CustomerName",
                table: "ProductionOrders");

            migrationBuilder.DropColumn(
                name: "ExecutorName",
                table: "ProductionOrders");

            migrationBuilder.DropColumn(
                name: "PreOrderDate",
                table: "ProductionOrders");

            migrationBuilder.DropColumn(
                name: "IsActual",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Components");

            migrationBuilder.RenameColumn(
                name: "CustomerType",
                table: "ProductionOrders",
                newName: "Quantity");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ProductionOrders",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "ComponentId",
                table: "ProductionOrders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionOrders_Components_ComponentId",
                table: "ProductionOrders",
                column: "ComponentId",
                principalTable: "Components",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
