using CoreClassLibrary.Entities;
using CoreClassLibrary.Services;

namespace CoreTestProject.Services
{
    public class StatistikyServiceTest : AbstractTest
    {
        [Fact]
        public void NactiVikendoveProdeje()
        {
            // Vytvoření čisté in-memory databáze.
            using var context = VytvorInMemoryContext();

            // Příprava testovacích entit.
            var znacka = new Znacka { Nazev = "Audi" };
            var model = new Model { Nazev = "A4", Znacka = znacka };

            var vikendoveDatum = new Datum { Hodnota = new DateTime(2026, 7, 26), Vikend = true }; // Neděle
            var vsedniDatum = new Datum { Hodnota = new DateTime(2026, 7, 27), Vikend = false };   // Pondělí

            // Položka 1: Víkend (Cena: 100 000, DPH: 21% -> S DPH: 121 000)
            var polozkaVikend1 = new Polozka { Model = model, Datum = vikendoveDatum, Cena = 100000m, Dph = 21m };
            // Položka 2: Víkend (Cena: 200 000, DPH: 10% -> S DPH: 220 000)
            var polozkaVikend2 = new Polozka { Model = model, Datum = vikendoveDatum, Cena = 200000m, Dph = 10m };
            // Položka 3: Všední den (Měl by být ignorován)
            var polozkaVsedni = new Polozka { Model = model, Datum = vsedniDatum, Cena = 500000m, Dph = 21m };

            context.Polozky.AddRange(polozkaVikend1, polozkaVikend2, polozkaVsedni);
            context.SaveChanges();

            var service = new StatistikyService(context);

            var vysledek = service.NactiVikendoveProdeje();

            // Musí existovat pouze jeden řádek pro Audi A4
            Assert.Single(vysledek);

            var statistika = vysledek.First();
            Assert.Equal("Audi", statistika.VyrobceNazev);
            Assert.Equal("A4", statistika.ModelNazev);

            // Očekávaná cena bez DPH: 100 000 + 200 000 = 300 000
            Assert.Equal(300000m, statistika.BezDph);

            // Očekávaná cena s DPH: 121 000 + 220 000 = 341 000
            Assert.Equal(341000m, statistika.VcetneDph);
        }
    }
}
