using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modeline.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FirstMigrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BaseCoefficient",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Coefficient = table.Column<float>(type: "real", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    LowerLimit = table.Column<float>(type: "real", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaseCoefficient", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FixedCosts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Cost = table.Column<float>(type: "real", nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixedCosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Weight = table.Column<float>(type: "real", nullable: false),
                    PrintingTime = table.Column<float>(type: "real", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DifficultyCoefficientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialCoefficientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrintingDate = table.Column<DateOnly>(type: "date", nullable: false),
                    FilamentCost = table.Column<float>(type: "real", nullable: false),
                    ElectricityCost = table.Column<float>(type: "real", nullable: false),
                    TotalCost = table.Column<float>(type: "real", nullable: false),
                    MainSalesFee = table.Column<float>(type: "real", nullable: false),
                    SalePrice = table.Column<float>(type: "real", nullable: false),
                    Profit = table.Column<float>(type: "real", nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_BaseCoefficient_DifficultyCoefficientId",
                        column: x => x.DifficultyCoefficientId,
                        principalTable: "BaseCoefficient",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Products_BaseCoefficient_MaterialCoefficientId",
                        column: x => x.MaterialCoefficientId,
                        principalTable: "BaseCoefficient",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaseCoefficient_Name",
                table: "BaseCoefficient",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FixedCosts_Name",
                table: "FixedCosts",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_DifficultyCoefficientId",
                table: "Products",
                column: "DifficultyCoefficientId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_MaterialCoefficientId",
                table: "Products",
                column: "MaterialCoefficientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FixedCosts");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "BaseCoefficient");
        }
    }
}
