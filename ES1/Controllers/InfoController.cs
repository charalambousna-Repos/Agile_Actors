using ES1.Services;
using Microsoft.AspNetCore.Mvc;

namespace ES1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InfoController : ControllerBase
    {
        private readonly IAggregationService _aggregationService;
        private readonly StatsService _statsService;

        public InfoController(IAggregationService aggregationService, StatsService statsService)
        {
            _aggregationService = aggregationService;
            _statsService = statsService;
        }

        [HttpGet(Name = "GetAggregatedInfo")]
        public async Task<IActionResult> Get([FromQuery] string? category,
        [FromQuery] string? sort)
        {
            var result = await _aggregationService.GetAggregatedData();
            return Ok(result);
        }

        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            return Ok(_statsService.GetStats());
        }

    }
}
