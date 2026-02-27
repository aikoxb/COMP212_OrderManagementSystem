using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // Needed for EF Core
using OrderManagerLibrary.Models; // Access to model classes

namespace OrderManagerLibrary
{
    public class OMSContext : DbContext
    {
        //Properties - map C# classes to SQL tables
        public DbSet<Product> Product { get; set; }  //Connects to Product table
        public DbSet<Shopper> Shopper { get; set; } //Connects to Shopper table
        public DbSet<Basket> Basket { get; set; } //Connects to Basket table
        public DbSet<BasketItem> BasketItem { get; set; } //Connects to BasketItem table

        //Set up all tables' relationships and keys
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Set primary key for tables using HasKey()
            modelBuilder.Entity<Shopper>().HasKey(s => s.IdShopper); //for Shopper table using IdShopper
            modelBuilder.Entity<Basket>().HasKey(b => b.IdBasket); //for Basket table using IdBasket
            modelBuilder.Entity<BasketItem>().HasKey(bi => bi.IdBasketItem); //for BasketItem table using IdBasketItem
            modelBuilder.Entity<Product>().HasKey(p => p.IdProduct); //for Product table using IdProduct

            //One Shopper can have many Baskets, linked by IdShopper
            modelBuilder.Entity<Basket>()
                .HasOne(b => b.Shopper) //A Basket has one Shopper
                .WithMany(s => s.Baskets) //A Shopper has many Baskets
                .HasForeignKey(b => b.IdShopper); //Use IdShopper as foreign key

            //One Basket can have many BasketItems, linked by IdBasket
            modelBuilder.Entity<BasketItem>()
                .HasOne(bi => bi.Basket) //A BasketItem has one Basket
                .WithMany(b => b.BasketItems) //A Basket has many BasketItems
                .HasForeignKey(bi => bi.IdBasket); //Use IdBasket as foreign key

            //One Product can have many BasketItems, linked by IdProduct
            modelBuilder.Entity<BasketItem>()
                .HasOne(bi => bi.Product) //A BasketItem has one Product
                .WithMany(p => p.BasketItems) //A Product has many BasketItems
                .HasForeignKey(bi => bi.IdProduct); //Use IdProduct as foreign key
        }

        //Set up the database connection
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Use SQL Server LocalDB to connect
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=OMS;");
        }
    }
}
