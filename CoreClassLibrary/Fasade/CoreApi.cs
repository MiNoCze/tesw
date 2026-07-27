using CoreClassLibrary.Dto;

namespace CoreClassLibrary.Fasade
{
    /// <summary>
    /// Definuje rozhranní mezi frontendem a backendem.
    /// </summary>
    public interface CoreApi
    {
        /// <summary>
        /// Pársuje XML, čistí specifické formáty (např. 500.000,- na 500000) a ukládá data.
        /// </summary>
        /// <param name="filePath">Cesta k XML souboru.</param>
        /// <returns>Informační zpráva o průběhu importu.</returns>
        string ImportujXml(string filePath);

        /// <summary>
        /// Pro každý model sečte celkovou cenu vozů prodaných o víkendu a vypočítá celkovou cenu s DPH.
        /// </summary>
        /// <returns>Statistika jednotlivých modelů.</returns>
        List<StatistikaModeluDto> NactiVikendoveProdeje();
    }
}
