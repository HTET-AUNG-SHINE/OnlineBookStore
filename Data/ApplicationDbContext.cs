using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OnlineBookStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet properties for all entities
        public DbSet<Book> Books { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<FAQ> FAQs { get; set; }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure decimal precision for Price
            builder.Entity<Book>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);

            // Book seed data
            builder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "The Midnight Library",
                    Author = "Matt Haig",
                    Category = "Fiction",
                    Price = 24.99m,
                    Stock = 15,
                    Rating = 4.5,
                    ReviewCount = 128,
                    Description = "Between life and death there is a library, and within that library, the shelves go on forever.",
                    ImageURL = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400&h=600&fit=crop",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new Book
                {
                    Id = 2,
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    Category = "Self-Help",
                    Price = 19.99m,
                    Stock = 42,
                    Rating = 4.8,
                    ReviewCount = 256,
                    Description = "Learn how tiny changes can lead to remarkable results.",
                    ImageURL = "https://images.unsplash.com/photo-1589829085413-56de8ae18c73?w=400&h=600&fit=crop",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new Book
                {
                    Id = 3,
                    Title = "Project Hail Mary",
                    Author = "Andy Weir",
                    Category = "Science Fiction",
                    Price = 27.99m,
                    Stock = 8,
                    Rating = 4.7,
                    ReviewCount = 89,
                    Description = "A lone astronaut must save humanity from extinction.",
                    ImageURL = "https://images.unsplash.com/photo-1446776811953-b23d57bd21aa?w=400&h=600&fit=crop",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new Book
                {
                    Id = 4,
                    Title = "The Silent Patient",
                    Author = "Alex Michaelides",
                    Category = "Mystery",
                    Price = 22.99m,
                    Stock = 23,
                    Rating = 4.4,
                    ReviewCount = 167,
                    Description = "A woman shoots her husband and never speaks another word.",
                    ImageURL = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?w=400&h=600&fit=crop",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                }
            );
            // FAQ seed data
            builder.Entity<FAQ>().HasData(
                new FAQ
                {
                    Id = 1,
                    Question = "How do I place an order?",
                    Answer = "Browse our collection, add books to your cart, and proceed to checkout. You can pay using credit card, PayPal, or other available payment methods.",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new FAQ
                {
                    Id = 2,
                    Question = "What are the shipping options?",
                    Answer = "We offer standard shipping (5-7 business days), express shipping (2-3 business days), and overnight delivery. Free shipping on orders over $35.",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new FAQ
                {
                    Id = 3,
                    Question = "Can I return a book?",
                    Answer = "Yes, we accept returns within 30 days of purchase. Books must be in original condition. Contact our support team to initiate a return.",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new FAQ
                {
                    Id = 4,
                    Question = "Do you offer gift cards?",
                    Answer = "Yes! Gift cards are available in denominations of $10, $25, $50, and $100. They can be purchased online and sent via email.",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                }
            );

            // AboutUs seed data
            builder.Entity<AboutUs>().HasData(
                new AboutUs
                {
                    Id = 1,
                    Title = "Our Story",
                    Content = "Inkspire Reads was founded in 2025 with a simple mission: to connect readers with the books they'll love. What started as a small online bookstore has grown into a community of passionate readers and book lovers.",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new AboutUs
                {
                    Id = 2,
                    Title = "Our Mission",
                    Content = "We believe that books have the power to transform lives. Our mission is to make quality literature accessible to everyone, offering a curated selection of titles across all genres at competitive prices.",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                },
                new AboutUs
                {
                    Id = 3,
                    Title = "Why Choose Us",
                    Content = "With over 10,000 titles, free shipping on orders over $35, and a 30-day return policy, we make book shopping easy and enjoyable. Our team of book enthusiasts is always ready to help you find your next great read.",
                    DateCreated = new DateTime(2024, 1, 1),
                    DateUpdated = new DateTime(2024, 1, 1)
                }
            );



        }
    }
}
