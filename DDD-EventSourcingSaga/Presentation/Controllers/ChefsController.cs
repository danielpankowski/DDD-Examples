using DDD_EventSourcingSaga.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DDD_EventSourcingSaga.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChefsController(ChefAppService _chefAppService) : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateChef(string name, int maxTable)
        {
            _chefAppService.CreateChef(name, maxTable);
            return Ok();
        }
    }
}
