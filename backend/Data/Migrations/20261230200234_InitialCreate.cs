using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GectorSale.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261230200234_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "idempotency_records",
            columns: table => new
            {
                Key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                OrderPublicId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Action = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                StatusCode = table.Column<int>(type: "integer", nullable: false),
                ResponseJson = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_idempotency_records", x => x.Key);
            });

        migrationBuilder.CreateTable(
            name: "orders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PublicId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                AccessToken = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                IsDemo = table.Column<bool>(type: "boolean", nullable: false),
                OrderNumber = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Step = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                PaymentStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Confirmed = table.Column<bool>(type: "boolean", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false),
                PayerName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                PayerInn = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                PayerKpp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                PayerAddress = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                PayerEmail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                PayerIsFictional = table.Column<bool>(type: "boolean", nullable: false),
                PayerNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_orders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "audit_entries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                Actor = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Action = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                DetailsJson = table.Column<string>(type: "jsonb", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_audit_entries", x => x.Id);
                table.ForeignKey(
                    name: "FK_audit_entries_orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "invoices",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                Number = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false),
                Scope = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                IncludedCount = table.Column<int>(type: "integer", nullable: false),
                TotalKopecks = table.Column<long>(type: "bigint", nullable: false),
                Paid = table.Column<bool>(type: "boolean", nullable: false),
                Voided = table.Column<bool>(type: "boolean", nullable: false),
                IssuedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                PaidAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                SnapshotJson = table.Column<string>(type: "jsonb", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_invoices", x => x.Id);
                table.ForeignKey(
                    name: "FK_invoices_orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "order_items",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                LineNo = table.Column<int>(type: "integer", nullable: false),
                ClientName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                SupplierName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                SupplierSku = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                Unit = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                UnitPriceKopecks = table.Column<long>(type: "bigint", nullable: true),
                LineTotalKopecks = table.Column<long>(type: "bigint", nullable: true),
                ShippingEta = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_items", x => x.Id);
                table.ForeignKey(
                    name: "FK_order_items_orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "payments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                Provider = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                ExternalId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                AmountKopecks = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payments", x => x.Id);
                table.ForeignKey(
                    name: "FK_payments_orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_audit_entries_OrderId",
            table: "audit_entries",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_invoices_OrderId_Version",
            table: "invoices",
            columns: new[] { "OrderId", "Version" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_order_items_OrderId_LineNo",
            table: "order_items",
            columns: new[] { "OrderId", "LineNo" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_orders_PublicId",
            table: "orders",
            column: "PublicId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_payments_OrderId",
            table: "payments",
            column: "OrderId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "audit_entries");

        migrationBuilder.DropTable(
            name: "idempotency_records");

        migrationBuilder.DropTable(
            name: "invoices");

        migrationBuilder.DropTable(
            name: "order_items");

        migrationBuilder.DropTable(
            name: "payments");

        migrationBuilder.DropTable(
            name: "orders");
    }
}
