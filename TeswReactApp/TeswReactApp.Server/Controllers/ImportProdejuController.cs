using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Dto;
using CoreClassLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using TeswReactApp.Server.Dto;

namespace TeswReactApp.Server.Controllers
{
    /// <summary>
    /// Zpřístupňuje CoreApi pomocí REST API. Metody vrací data ve formátu JSON.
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

        [HttpPost]
        [Route("importujxml")]
        [Produces("application/json")]
        public Message ImportujXml([FromForm] IFormFile file)
        {
            Message result = new Message();
            using (var memoryStream = new MemoryStream())
            {
                file.CopyTo(memoryStream);
                CoreService coreService = new CoreService(context);
                result.Text = coreService.ImportujXml(memoryStream);
            }
            return result;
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