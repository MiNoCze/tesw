using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Dto;
using CoreClassLibrary.Fasade;

namespace CoreClassLibrary.Services
{
    public class CoreService : CoreApi
    {
        private readonly ProdejDbContext context;

        public CoreService(ProdejDbContext dbContext)
        {
            context = dbContext;
        }

        public string ImportujXml(string filePath)
        {
            XmlImportService xmlImportService = new XmlImportService(context);
            return xmlImportService.ImportujXml(filePath);
        }

        public List<StatistikaModeluDto> NactiVikendoveProdeje()
        {
            StatistikyService statistikyService = new StatistikyService(context);
            return statistikyService.NactiVikendoveProdeje();
        }
    }
}
