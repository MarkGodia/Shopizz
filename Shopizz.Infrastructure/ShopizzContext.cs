using Microsoft.EntityFrameworkCore;
using Shopizz.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;



namespace Shopizz.Infrastructure
{
    public class ShopizzContext : DbContext
    {
        public DbSet<User> Users {  get; set; }
        public DbSet<Seller> Sellers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Order> Orders {  get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ChartMessage> ChartMessages { get; set; }
        public DbSet<Cart> Carts { get; set; }

        public ShopizzContext(DbContextOptions<ShopizzContext> options) : base(options)
        { 

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);


 
            modelBuilder.Entity<Product>()      
            .HasOne(p => p.Seller)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.SellerId);

        }
    }
}
