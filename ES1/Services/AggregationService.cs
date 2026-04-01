using ES1.Models;
using ES1.Services.Github;
using ES1.Services.News;
using ES1.Services.Weather;

namespace ES1.Services
{
    public class AggregationService : IAggregationService
    {
        private readonly WeatherService _weatherService;
        private readonly GithubService _githubService;
        private readonly NewsService _newsService;

        public AggregationService(WeatherService weatherService, GithubService githubService, NewsService newsService) 
        {
            _weatherService = weatherService;
            _githubService = githubService;
            _newsService = newsService;
        }

        public async Task<Response> GetAggregatedData()
        {
            //1st
            var weather = _weatherService.GetWeatherAsync();

            //2nd
            var gitHub = _githubService.GetGitHubAsync();

            //3rd
            var news = _newsService.GetNewsAsync();


            await Task.WhenAll(weather, gitHub, news);

            return new Response
            {
                Weather = weather.Result,
                News = news.Result,
                GitHub = gitHub.Result
            };
        }
    }
}
