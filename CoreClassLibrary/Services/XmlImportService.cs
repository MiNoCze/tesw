using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Entities;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace CoreClassLibrary.Services
{
    internal class XmlImportService : IXmlImportService
    {
        private readonly ProdejDbContext context;

        public XmlImportService(ProdejDbContext dbContext)
        {
            context = dbContext;
        }

        public string ImportujXml(Stream stream)
        {
            StringBuilder messageBuilder = new StringBuilder();

            // Před zavoláním XDocument.Load(stream) zajistit, že je stream na začátku.
            if (stream.CanSeek)
            {
                stream.Seek(0, SeekOrigin.Begin);
            }
            if (stream.Length == 0)
            {
                throw new ArgumentException("Nahraný XML soubor je prázdný.");
            }
            if (stream.Length > 8388608)
            {
                throw new ArgumentException("Soubor nesmí být větší než 8 MB.");
            }
            int cisloRadku = 0;
            XDocument doc = XDocument.Load(stream);
            var polozkyNodes = doc.Descendants("polozka");

            foreach (var node in polozkyNodes)
            {
                string? znackaNazev = node.Element("model")?.Element("znacka")?.Value ?? null;
                string? modelNazev = node.Element("model")?.Element("nazev")?.Value ?? null;
                string? datumString = node.Element("datum")?.Value ?? null;
                string? cenaString = node.Element("cena")?.Value ?? null;
                string? dphString = node.Element("dph")?.Value ?? null;

                if (znackaNazev == null || modelNazev == null || datumString == null || cenaString == null || dphString == null)
                {
                    if (messageBuilder.Length == 0)
                    {
                        messageBuilder.Append($"Chyba: Chybí hodnota v XML souboru na řádku {cisloRadku}");
                    }
                    else
                    {
                        messageBuilder.Append($", {cisloRadku}.");
                    }
                    continue;
                }

                // Zpracování data a víkendu.
                DateTime parsedDate = DateTime.ParseExact(datumString, new[] { "dd.MM.yyyy", "d.M.yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None);
                bool jeVikend = parsedDate.DayOfWeek == DayOfWeek.Saturday || parsedDate.DayOfWeek == DayOfWeek.Sunday;

                // Parsování ceny (odstranění teček a textu ",-").
                string cistaCena = cenaString.Replace(".", "").Replace(",-", "").Trim();
                decimal cena = decimal.Parse(cistaCena, CultureInfo.InvariantCulture);
                decimal dphProcento = decimal.Parse(dphString, CultureInfo.InvariantCulture);

                // Kontrola existující struktury v DB pro zamezení duplicit.
                var znacka = context.Znacky.FirstOrDefault(z => z.Nazev == znackaNazev);
                if (znacka == null)
                {
                    znacka = new Znacka { Nazev = znackaNazev };
                    context.Znacky.Add(znacka);
                    context.SaveChanges();
                }

                var model = context.Modely.FirstOrDefault(m => m.Nazev == modelNazev && m.IdZnacka == znacka.Id);
                if (model == null)
                {
                    model = new Model { Nazev = modelNazev, Znacka = znacka };
                    context.Modely.Add(model);
                    context.SaveChanges();
                }

                var datum = context.Data.FirstOrDefault(d => d.Hodnota == parsedDate);
                if (datum == null)
                {
                    datum = new Datum { Hodnota = parsedDate, Vikend = jeVikend };
                    context.Data.Add(datum);
                    context.SaveChanges();
                }

                // Vytvoření samotné položky.
                var polozka = new Polozka
                {
                    Model = model,
                    Datum = datum,
                    Cena = cena,
                    Dph = dphProcento
                };

                context.Polozky.Add(polozka);
                cisloRadku++;
            }

            context.SaveChanges();

            return messageBuilder.Length == 0 ? "Import XML byl úspěšný." : messageBuilder.ToString();
        }
    }
}
