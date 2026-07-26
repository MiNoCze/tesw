using CoreClassLibrary.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace CoreTestProject
{
    public abstract class AbstractTest
    {
        // Pomocná metoda pro vytvoření čistého kontextu v paměti.
        protected ProdejDbContext VytvorInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ProdejDbContext>()
                // Unikátní název databáze zajistí izolaci jednotlivých testů.
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ProdejDbContext(options);
        }
    }
}
