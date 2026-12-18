using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnumsAsNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rewrite stored names as numbers, then cast; the provider cannot cast text to integer on its own
            migrationBuilder.Sql(@"
                UPDATE product_media SET
                    type = CASE type WHEN 'Document' THEN '3' WHEN 'Image' THEN '1' WHEN 'Video' THEN '2' ELSE type END;
                UPDATE product_relations SET
                    type = CASE type WHEN 'Accessory' THEN '2' WHEN 'Alternative' THEN '3' WHEN 'CrossSell' THEN '5' WHEN 'FrequentlyBoughtTogether' THEN '7' WHEN 'Related' THEN '1' WHEN 'Replacement' THEN '4' WHEN 'Upsell' THEN '6' ELSE type END;
                UPDATE products SET
                    status = CASE status WHEN 'Archived' THEN '5' WHEN 'Draft' THEN '1' WHEN 'Hidden' THEN '4' WHEN 'PendingApproval' THEN '2' WHEN 'Published' THEN '3' ELSE status END,
                    kind = CASE kind WHEN 'Digital' THEN '2' WHEN 'Physical' THEN '1' WHEN 'Service' THEN '3' WHEN 'Subscription' THEN '4' ELSE kind END;
                UPDATE specification_definitions SET
                    data_type = CASE data_type WHEN 'Boolean' THEN '4' WHEN 'Date' THEN '5' WHEN 'Decimal' THEN '3' WHEN 'Number' THEN '2' WHEN 'Text' THEN '1' ELSE data_type END;
                UPDATE warranty_policies SET
                    type = CASE type WHEN 'Distributor' THEN '3' WHEN 'Extended' THEN '4' WHEN 'Manufacturer' THEN '1' WHEN 'Seller' THEN '2' ELSE type END,
                    duration_unit = CASE duration_unit WHEN 'Day' THEN '1' WHEN 'Month' THEN '2' WHEN 'Year' THEN '3' ELSE duration_unit END;
                ALTER TABLE product_media
                    ALTER COLUMN type TYPE smallint USING type::smallint;
                ALTER TABLE product_relations
                    ALTER COLUMN type TYPE smallint USING type::smallint;
                ALTER TABLE products
                    ALTER COLUMN status TYPE smallint USING status::smallint,
                    ALTER COLUMN kind TYPE smallint USING kind::smallint;
                ALTER TABLE specification_definitions
                    ALTER COLUMN data_type TYPE smallint USING data_type::smallint;
                ALTER TABLE warranty_policies
                    ALTER COLUMN type TYPE smallint USING type::smallint,
                    ALTER COLUMN duration_unit TYPE smallint USING duration_unit::smallint;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "warranty_policies",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "duration_unit",
                table: "warranty_policies",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "data_type",
                table: "specification_definitions",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "products",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "kind",
                table: "products",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "product_relations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "product_media",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");
        }
    }
}
