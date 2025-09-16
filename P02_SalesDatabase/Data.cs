using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase
{
    public class ApplicationDbContext: DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=P02_SalesDatabase;Integrated Security=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Product
            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(50)
                      .IsUnicode();

                entity.Property(p => p.Quantity)
                      .IsRequired();

                entity.Property(p => p.Price)
                      .IsRequired();

                entity.Property(p => p.Description)
                      .HasMaxLength(250)
                      .HasDefaultValue("No description");
            });


            // Customer
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100)
                      .IsUnicode();

                entity.Property(c => c.Email)
                      .IsRequired()
                      .HasMaxLength(80)
                      .IsUnicode(false);

                entity.Property(c => c.CreaditCardNumber)
                      .IsRequired();
            });

            // Store
            modelBuilder.Entity<Store>(entity =>
            {
                entity.Property(s => s.Name)
                      .IsRequired()
                      .HasMaxLength(80)
                      .IsUnicode();
            });

            // Sale
            // Sale
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.Property(s => s.Date)
                      .HasDefaultValueSql("GETDATE()"); 
            });

        }
    }
}
