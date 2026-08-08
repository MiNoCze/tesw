using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Dto;
using CoreClassLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace TeswReactApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImportProdejuController : ControllerBase
    {
        public string ImportujXml(string filePath)
        {
            ProdejDbContext context = new ProdejDbContext();
            CoreService coreService = new CoreService(context);
            return coreService.ImportujXml(filePath);
        }

        [HttpGet]
        [Produces("application/json")]
        [ResponseCache(NoStore = true)]
        public IEnumerable<StatistikaModeluDto> NactiVikendoveProdeje()
        {
            ProdejDbContext context = new ProdejDbContext();
            CoreService coreService = new CoreService(context);
            List<StatistikaModeluDto> statistikaModeluDtoList = coreService.NactiVikendoveProdeje();
            return statistikaModeluDtoList;
        }
    }
}