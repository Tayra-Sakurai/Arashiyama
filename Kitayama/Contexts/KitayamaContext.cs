using Kitayama.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitayama.Contexts
{
    public class KitayamaContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<LargeCategory> LargeCategories { get; set; }
        public DbSet<SmallCategory> SmallCategories { get; set; }

        public KitayamaContext(DbContextOptions<KitayamaContext> options)
            : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .Property(c => c.CategoryId)
                .HasColumnName("CategoryId");

            modelBuilder.Entity<LargeCategory>()
                .Property(c => c.CategoryId)
                .HasColumnName("CategoryId");

            modelBuilder.Entity<SmallCategory>()
                .Property(c => c.CategoryId)
                .HasColumnName("CategoryId");

            modelBuilder.Entity<Item>();

            modelBuilder.Entity<PaymentMethod>();
        }
    }
}
