using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWatchlist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "watchlist_entries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    member_name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    auction_lot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_watchlist_entries", x => x.id);
                    table.ForeignKey(
                        name: "fk_watchlist_entries_auction_lots_auction_lot_id",
                        column: x => x.auction_lot_id,
                        principalTable: "auction_lots",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_watchlist_entries_auction_lot_id",
                table: "watchlist_entries",
                column: "auction_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_watchlist_entries_member_name_auction_lot_id",
                table: "watchlist_entries",
                columns: new[] { "member_name", "auction_lot_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "watchlist_entries");
        }
    }
}
