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

        /// <summary>
        /// Retrieves aggregated data from Weather, GitHub, and News services.
        /// Optionally filter results by category (weather, github, news).
        /// </summary>
        /// <param name="category"></param>
        /// Optional category filter. Supported values: weather, github, news.
        /// <returns></returns>
        [HttpGet(Name = "GetInfo")]
        public async Task<IActionResult> Get([FromQuery] string? category)
        {
            var result = await _aggregationService.GetAggregatedData();

            category = category?.ToLower().Trim();

            if (!string.IsNullOrEmpty(category))
            {
                return category.ToLower() switch
                {
                    "news" => Ok(result.News),
                    "weather" => Ok(result.Weather),
                    "github" => Ok(result.GitHub),
                    _ => BadRequest("Invalid category"),
                };
            }

            return Ok(result);
        }

        /// <summary>
        /// Returns statistics about the number of calls and their average duration.
        /// </summary>
        /// <returns></returns>
        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            return Ok(_statsService.GetStats());
        }
    }
}
