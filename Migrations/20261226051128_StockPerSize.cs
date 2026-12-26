using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlvckDistrict.API.Migrations
{
    /// <inheritdoc />
    public partial class StockPerSize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductSizes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSizes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSizes_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductSizes_ProductId_Size",
                table: "ProductSizes",
                columns: new[] { "ProductId", "Size" },
                unique: true);

            // Keep the old comma-separated sizes. Their split is unknown, so they start at 0
            // and the old total stays in Products.Stock for reference.
            migrationBuilder.Sql(@"
INSERT INTO ProductSizes (ProductId, Size, Stock, Position)
SELECT x.ProductId, x.Size, 0,
       ROW_NUMBER() OVER (PARTITION BY x.ProductId ORDER BY x.Pos) - 1
FROM (
    SELECT p.Id AS ProductId,
           LEFT(LTRIM(RTRIM(v.value)), 30) AS Size,
           MIN(CHARINDEX(',' + v.value + ',', ',' + p.Sizes + ',')) AS Pos
    FROM Products p
    CROSS APPLY STRING_SPLIT(p.Sizes, ',') v
    WHERE LTRIM(RTRIM(v.value)) <> ''
    GROUP BY p.Id, LEFT(LTRIM(RTRIM(v.value)), 30)
) x;");

            migrationBuilder.DropColumn(
                name: "Sizes",
                table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Sizes",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.Sql(@"
UPDATE p SET Sizes = (
    SELECT STRING_AGG(s.Size, ',') WITHIN GROUP (ORDER BY s.Position)
    FROM ProductSizes s WHERE s.ProductId = p.Id)
FROM Products p;");

            migrationBuilder.DropTable(
                name: "ProductSizes");
        }
    }
}
