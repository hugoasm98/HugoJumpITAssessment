using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HugoZeissAssessment.Migrations;

/// <inheritdoc />
public partial class _20261216121529_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Product",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Product", x => x.Id);
            });
        migrationBuilder.Sql("""
            UPDATE sqlite_sequence
            SET seq = 99999
            WHERE name = 'Product';

            INSERT INTO sqlite_sequence (name, seq)
            SELECT 'Product', 99999
            WHERE NOT EXISTS (
                SELECT 1
                FROM sqlite_sequence
                WHERE name = 'Product'
            );
        """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Product");
        migrationBuilder.Sql("""
            DELETE FROM sqlite_sequence
            WHERE name = 'Products';
        """);
    }
}
