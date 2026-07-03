using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using опять_экзамен.Новая_папка;

namespace опять_экзамен.Новая_папка1
{
    class ContextDB : DbContext
    {
        public DbSet<Category> categories {  get; set; } 

        public DbSet<Product> products { get; set; }

        public DbSet<User> users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=KOMPUKTER\SQLEXPRESS; Database=URO; Trusted_Connection=True; TrustServerCertificate=True");
        }
    }
}
