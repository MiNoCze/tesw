using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Dto;
using CoreClassLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace TeswReactApp.Server.Controllers
{
    /// <summary>
    /// Zpřístupňuje CoreApi pomocí OpenApi. Metody vrací data ve formátu JSON.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ImportProdejuController : ControllerBase
    {
        private readonly ProdejDbContext context;

        public ImportProdejuController(ProdejDbContext dbContext)
        {
            context = dbContext;
        }

        public string ImportujXml(string filePath)
        {
            CoreService coreService = new CoreService(context);
            return coreService.ImportujXml(filePath);
        }

        [HttpGet]
        [Produces("application/json")]
        [ResponseCache(NoStore = true)]
        public IEnumerable<StatistikaModeluDto> NactiVikendoveProdeje()
        {
            CoreService coreService = new CoreService(context);
            List<StatistikaModeluDto> statistikaModeluDtoList = coreService.NactiVikendoveProdeje();
            return statistikaModeluDtoList;
        }
    }
}