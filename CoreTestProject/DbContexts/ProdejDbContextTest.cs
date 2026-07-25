using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreTestProject.DbContexts
{
    public class ProdejDbContextTest
    {
        // Pomocná metoda pro vytvoření čistého kontextu v paměti
        private ProdejDbContext VytvorInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ProdejDbContext>()
                // Unikátní název databáze zajistí izolaci jednotlivých testů
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ProdejDbContext(options);
        }

        [Fact]
        public void VytvoreniZnacky()
        {
            using var context = VytvorInMemoryContext();
            var znacka = new Znacka { Nazev = "Škoda" };

            context.Znacky.Add(znacka);
            context.SaveChanges();

            var ulozenaZnacka = context.Znacky.FirstOrDefault(z => z.Nazev == "Škoda");

            Assert.NotNull(ulozenaZnacka);
            Assert.Equal("Škoda", ulozenaZnacka.Nazev);
            Assert.True(ulozenaZnacka.Id > 0);
        }
    }
}
