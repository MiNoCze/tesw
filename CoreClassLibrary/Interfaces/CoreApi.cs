namespace CoreClassLibrary.Interfaces
{
    /// <summary>
    /// Definuje rozhranní mezi frontendem a backendem.
    /// </summary>
    internal interface CoreApi
    {
        /// <summary>
        /// Pársuje XML, čistí specifické formáty (např. 500.000,- na 500000) a ukládá data.
        /// </summary>
        /// <param name="filePath">Cesta k XML souboru.</param>
        /// <returns>Informační zpráva o průběhu importu.</returns>
        string ImportujXml(string filePath);
    }
}
