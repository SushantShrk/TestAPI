using Microsoft.AspNetCore.Mvc;
using WebApi.Common;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IPositionService _positionService;

        public PortfolioController(IPositionService positionService)
        {
            _positionService = positionService;
        }


        [HttpPost("MarkPosition")]
        public IActionResult MarkPostion([FromBody] PositionModel request)
        {
            var position = _positionService.Markposition(request);
            return Ok(position);
        }

        [HttpGet("GetPositions")]
        public ActionResult<List<PositionModel>> GetPositions()
        {
            var positions = _positionService.GetPositions();
            return Ok(positions);
        }
 
    }
}
