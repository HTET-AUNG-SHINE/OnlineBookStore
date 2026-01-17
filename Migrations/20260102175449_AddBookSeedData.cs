using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineBookStore.Migrations
{
    /// <inheritdoc />
    public partial class AddBookSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CreatedBy", "DateCreated", "DateUpdated", "Description", "ImageURL", "Price", "Rating", "ReviewCount", "Stock", "Title", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "Matt Haig", "Fiction", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Between life and death there is a library, and within that library, the shelves go on forever.", "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400&h=600&fit=crop", 24.99m, 4.5, 128, 15, "The Midnight Library", null },
                    { 2, "James Clear", "Self-Help", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Learn how tiny changes can lead to remarkable results.", "https://images.unsplash.com/photo-1589829085413-56de8ae18c73?w=400&h=600&fit=crop", 19.99m, 4.7999999999999998, 256, 42, "Atomic Habits", null },
                    { 3, "Andy Weir", "Science Fiction", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A lone astronaut must save humanity from extinction.", "https://images.unsplash.com/photo-1446776811953-b23d57bd21aa?w=400&h=600&fit=crop", 27.99m, 4.7000000000000002, 89, 8, "Project Hail Mary", null },
                    { 4, "Alex Michaelides", "Mystery", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A woman shoots her husband and never speaks another word.", "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?w=400&h=600&fit=crop", 22.99m, 4.4000000000000004, 167, 23, "The Silent Patient", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
