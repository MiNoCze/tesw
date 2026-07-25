using Microsoft.EntityFrameworkCore;
using CoreClassLibrary.Entities;

namespace CoreClassLibrary.DbContexts
{
    public class ProdejDbContext : DbContext
    {
        public DbSet<Znacka> Znacky { get; set; }
        public DbSet<Model> Modely { get; set; }
        public DbSet<Datum> Data { get; set; }
        public DbSet<Polozka> Polozky { get; set; }

        public ProdejDbContext() : base()
        {
        }

        public ProdejDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ProdejDatabase");
            }
        }
    }
}
