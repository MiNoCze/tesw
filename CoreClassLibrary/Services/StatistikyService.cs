using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Dto;
using Microsoft.EntityFrameworkCore;

namespace CoreClassLibrary.Services
{
    public class StatistikyService : IStatistikyService
    {
        private readonly ProdejDbContext context;

        public StatistikyService(ProdejDbContext dbContext)
        {
            context = dbContext;
        }

        public List<StatistikaModeluDto> NactiVikendoveProdeje()
        {
            var statistiky = context.Polozky.Include(p => p.Model).ThenInclude(m => m.Znacka).Include(p => p.Datum)
                // Filtrujeme pouze položky prodané o víkendu.
                .Where(p => p.Datum.Vikend)

                // Seskupíme data podle ID značky a ID modelu, abychom mohli vytáhnout i jejich názvy.
                .GroupBy(p => new
                {
                    VyrobceNazev = p.Model.Znacka.Nazev,
                    ModelNazev = p.Model.Nazev
                })

                // Provedeme agregaci nad seskupenými daty.
                .Select(g => new StatistikaModeluDto
                {
                    VyrobceNazev = g.Key.VyrobceNazev,
                    ModelNazev = g.Key.ModelNazev,

                    // Součet základních cen bez DPH.
                    BezDph = g.Sum(p => p.Cena),

                    // Součet cen včetně DPH.
                    VcetneDph = g.Sum(p => p.Cena + (p.Cena / 100m * p.Dph))
                })
                // Seřadíme výstup pro lepší přehlednost.
                .OrderBy(s => s.VyrobceNazev)
                .ThenByDescending(s => s.VcetneDph)
                .ToList();

            return statistiky;
        }
    }
}
