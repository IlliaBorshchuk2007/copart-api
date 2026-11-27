using Microsoft.EntityFrameworkCore.Migrations;

namespace Infrastructure.Persistence.Migrations;

// Rename only: preserve records, relationships and legacy JSON without inventing vehicle data.
public partial class AdaptToCopart : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE books RENAME TO auction_lots;
            ALTER TABLE categories RENAME TO vehicle_categories;
            ALTER TABLE book_images RENAME TO lot_images;
            ALTER TABLE book_categories RENAME TO lot_categories;
            ALTER TABLE lot_images RENAME COLUMN book_id TO auction_lot_id;
            ALTER TABLE lot_categories RENAME COLUMN book_id TO auction_lot_id;
            ALTER TABLE lot_categories RENAME COLUMN category_id TO vehicle_category_id;
            ALTER TABLE auction_lots RENAME CONSTRAINT pk_books TO pk_auction_lots;
            ALTER TABLE vehicle_categories RENAME CONSTRAINT pk_categories TO pk_vehicle_categories;
            ALTER TABLE lot_images RENAME CONSTRAINT pk_book_images TO pk_lot_images;
            ALTER TABLE lot_categories RENAME CONSTRAINT pk_book_categories TO pk_lot_categories;
            ALTER TABLE lot_images RENAME CONSTRAINT fk_book_images_books_book_id TO fk_lot_images_auction_lots_auction_lot_id;
            ALTER TABLE lot_categories RENAME CONSTRAINT fk_book_categories_books_book_id TO fk_lot_categories_auction_lots_auction_lot_id;
            ALTER TABLE lot_categories RENAME CONSTRAINT fk_book_categories_categories_category_id TO fk_lot_categories_vehicle_categories_vehicle_category_id;
            ALTER INDEX ix_books_title RENAME TO ix_auction_lots_title;
            ALTER INDEX ix_categories_name RENAME TO ix_vehicle_categories_name;
            ALTER INDEX ix_book_images_book_id RENAME TO ix_lot_images_auction_lot_id;
            ALTER INDEX ix_book_categories_book_id RENAME TO ix_lot_categories_auction_lot_id;
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER INDEX ix_lot_categories_auction_lot_id RENAME TO ix_book_categories_book_id;
            ALTER INDEX ix_lot_images_auction_lot_id RENAME TO ix_book_images_book_id;
            ALTER INDEX ix_vehicle_categories_name RENAME TO ix_categories_name;
            ALTER INDEX ix_auction_lots_title RENAME TO ix_books_title;
            ALTER TABLE lot_categories RENAME CONSTRAINT fk_lot_categories_vehicle_categories_vehicle_category_id TO fk_book_categories_categories_category_id;
            ALTER TABLE lot_categories RENAME CONSTRAINT fk_lot_categories_auction_lots_auction_lot_id TO fk_book_categories_books_book_id;
            ALTER TABLE lot_images RENAME CONSTRAINT fk_lot_images_auction_lots_auction_lot_id TO fk_book_images_books_book_id;
            ALTER TABLE lot_categories RENAME CONSTRAINT pk_lot_categories TO pk_book_categories;
            ALTER TABLE lot_images RENAME CONSTRAINT pk_lot_images TO pk_book_images;
            ALTER TABLE vehicle_categories RENAME CONSTRAINT pk_vehicle_categories TO pk_categories;
            ALTER TABLE auction_lots RENAME CONSTRAINT pk_auction_lots TO pk_books;
            ALTER TABLE lot_categories RENAME COLUMN vehicle_category_id TO category_id;
            ALTER TABLE lot_categories RENAME COLUMN auction_lot_id TO book_id;
            ALTER TABLE lot_images RENAME COLUMN auction_lot_id TO book_id;
            ALTER TABLE lot_categories RENAME TO book_categories;
            ALTER TABLE lot_images RENAME TO book_images;
            ALTER TABLE vehicle_categories RENAME TO categories;
            ALTER TABLE auction_lots RENAME TO books;
            """);
    }
}
