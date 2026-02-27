using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAppBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddItemTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Amount", "Name", "Reason", "Status" },
                values: new object[,]
                {
                    { 1, 10000m, "รายการที่ 1", null, "รออนุมัติ" },
                    { 2, 20000m, "รายการที่ 2", null, "รออนุมัติ" },
                    { 3, 30000m, "รายการที่ 3", null, "รออนุมัติ" },
                    { 4, 40000m, "รายการที่ 4", null, "รออนุมัติ" },
                    { 5, 50000m, "รายการที่ 5", null, "รออนุมัติ" },
                    { 6, 60000m, "รายการที่ 6", null, "รออนุมัติ" },
                    { 7, 70000m, "รายการที่ 7", null, "รออนุมัติ" },
                    { 8, 80000m, "รายการที่ 8", null, "รออนุมัติ" },
                    { 9, 90000m, "รายการที่ 9", null, "รออนุมัติ" },
                    { 10, 100000m, "รายการที่ 10", null, "รออนุมัติ" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");
        }
    }
}
