using BooksTomko.Areas.Customer.Models;
using BooksTomko.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BooksTomko.Data
{
    public class BooksDbContext : IdentityDbContext
    {

        public BooksDbContext(DbContextOptions<BooksDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<ApplicationUser>ApplicationUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(

                new Category { CategoryID = 1, Name = "Travel", Description = "This is the description for the travel category" },

                new Category { CategoryID = 2, Name = "Fiction", Description = "This is the description for the fiction category" },

                new Category { CategoryID = 3, Name = "Technology", Description = "This is the description for the technology category" }

                );

            modelBuilder.Entity<Book>().HasData(

                new Book
                {
                    BookID = 1,
                    BookTitle = "Harry Potter and the Prisoner of Azkaban",
                    Author = "J.K. Rowling",
                    Description = "When the Kight Bus crashes ",
                    Price = 22.91m,
                    CategoryID = 2,
                    ImgUrl = ""
                },

                new Book
                {
                    BookID = 2,
                    BookTitle = "USA National Parks: Lands of Wonder",
                    Author = "DK Travel",
                    Description = "The USA's National Parks .",
                    Price = 16.80m,
                    CategoryID = 2,
                    ImgUrl = ""
                },

                new Book
                {
                    BookID = 3,
                    BookTitle = "OCP Oracle Certified Professional Java SE 17 Developer Study Guide: Exam 170-829",
                    Author = "Scott Selikoff",
                    Description = "In the OCP Oracle .",
                    Price = 36.99m,
                    CategoryID = 3,
                    ImgUrl = ""
                }

                );
        }

    }
}
