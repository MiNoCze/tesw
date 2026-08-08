using CoreClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreClassLibrary.DbContexts
{
    public class ProdejDbContext : DbContext
    {
        public DbSet<Znacka> Znacky { get; set; } = null!;
        public DbSet<Model> Modely { get; set; } = null!;
        public DbSet<Datum> Data { get; set; } = null!;
        public DbSet<Polozka> Polozky { get; set; } = null!;

        public ProdejDbContext()
        {
        }

        public ProdejDbContext(DbContextOptions<ProdejDbContext> options) : base(options)
        {
        }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=TeswWpfAppDb;TrustServerCertificate=True;");
            }
        }
    }
}