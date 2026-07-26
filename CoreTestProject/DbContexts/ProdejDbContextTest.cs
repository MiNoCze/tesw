using CoreClassLibrary.Entities;

namespace CoreTestProject.DbContexts
{
    public class ProdejDbContextTest : AbstractTest
    {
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
