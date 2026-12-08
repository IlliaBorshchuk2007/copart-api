using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuctionBidding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "auction_ends_at",
                table: "auction_lots",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "starting_price",
                table: "auction_lots",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.Sql("""
                UPDATE auction_lots
                SET starting_price = 1000,
                    auction_ends_at = NOW() + INTERVAL '10 hours'
                WHERE starting_price = 0
                   OR auction_ends_at = TIMESTAMPTZ '0001-01-01 00:00:00+00';
                """);

            migrationBuilder.CreateTable(
                name: "auction_bids",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    auction_lot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bidder_name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_auction_bids", x => x.id);
                    table.ForeignKey(
                        name: "fk_auction_bids_auction_lots_auction_lot_id",
                        column: x => x.auction_lot_id,
                        principalTable: "auction_lots",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_auction_bids_auction_lot_id_amount",
                table: "auction_bids",
                columns: new[] { "auction_lot_id", "amount" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auction_bids");

            migrationBuilder.DropColumn(
                name: "auction_ends_at",
                table: "auction_lots");

            migrationBuilder.DropColumn(
                name: "starting_price",
                table: "auction_lots");
        }
    }
}
