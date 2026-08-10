using CoreClassLibrary.Services;
using Microsoft.EntityFrameworkCore;

namespace CoreTestProject.Services
{
    public class CoreServiceTest : AbstractTest
    {
        [Fact]
        public void ImportujXml()
        {
            // Vytvoření testovacího XML řetězce odpovídajícího XSD
            string xmlObsah = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <prodej>
                <polozka>
                    <model>
                        <znacka>Škoda</znacka>
                        <nazev>Octavia</nazev>
                    </model>
                    <datum>26.07.2026</datum>
                    <cena>500.000,-</cena>
                    <dph>21</dph>
                </polozka>
            </prodej>";

            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, xmlObsah);

            string result;
            using var context = VytvorInMemoryContext();
            using (MemoryStream memoryStream = new MemoryStream())
            {
                using FileStream fileStream = new(tempPath, FileMode.Open, FileAccess.Read);
                fileStream.CopyTo(memoryStream);
                var service = new CoreService(context);
                result = service.ImportujXml(memoryStream);
            }

            // Assert
            var polozka = context.Polozky.Include(p => p.Model).ThenInclude(m => m.Znacka).Include(p => p.Datum).FirstOrDefault();

            Assert.False(string.IsNullOrEmpty(result));
            Assert.NotNull(polozka);
            Assert.Equal("Škoda", polozka.Model.Znacka.Nazev);
            Assert.Equal("Octavia", polozka.Model.Nazev);
            Assert.Equal(500000m, polozka.Cena);
            Assert.Equal(21m, polozka.Dph);

            // 26.07.2026 je neděle -> Vikend musí být true
            Assert.True(polozka.Datum.Vikend);

            // Clean up
            File.Delete(tempPath);
        }
    }
}
