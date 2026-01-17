using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineBookStore.Migrations
{
    /// <inheritdoc />
    public partial class AddFAQAndAboutUsSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AboutUs",
                columns: new[] { "Id", "Content", "CreatedBy", "DateCreated", "DateUpdated", "Title", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "Inkspire Reads was founded in 2020 with a simple mission: to connect readers with the books they'll love. What started as a small online bookstore has grown into a community of passionate readers and book lovers.", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Our Story", null },
                    { 2, "We believe that books have the power to transform lives. Our mission is to make quality literature accessible to everyone, offering a curated selection of titles across all genres at competitive prices.", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Our Mission", null },
                    { 3, "With over 10,000 titles, free shipping on orders over $35, and a 30-day return policy, we make book shopping easy and enjoyable. Our team of book enthusiasts is always ready to help you find your next great read.", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Why Choose Us", null }
                });

            migrationBuilder.InsertData(
                table: "FAQs",
                columns: new[] { "Id", "Answer", "CreatedBy", "DateCreated", "DateUpdated", "Question", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "Browse our collection, add books to your cart, and proceed to checkout. You can pay using credit card, PayPal, or other available payment methods.", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "How do I place an order?", null },
                    { 2, "We offer standard shipping (5-7 business days), express shipping (2-3 business days), and overnight delivery. Free shipping on orders over $35.", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "What are the shipping options?", null },
                    { 3, "Yes, we accept returns within 30 days of purchase. Books must be in original condition. Contact our support team to initiate a return.", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Can I return a book?", null },
                    { 4, "Yes! Gift cards are available in denominations of $10, $25, $50, and $100. They can be purchased online and sent via email.", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Do you offer gift cards?", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AboutUs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AboutUs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AboutUs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FAQs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FAQs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FAQs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FAQs",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
