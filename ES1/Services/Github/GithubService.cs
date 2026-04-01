using Microsoft.Extensions.Caching.Memory;

namespace ES1.Services.Github
{
    public class GithubService
    {
        private readonly HttpClient _httpClient;
        private readonly StatsService _statsService;
        private readonly IMemoryCache _cache;

        public GithubService(HttpClient httpClient, StatsService statsService, IMemoryCache cache)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _statsService = statsService ?? throw new ArgumentNullException(nameof(statsService));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("request");
        }

        public async Task<string> GetGitHubAsync()
        {
            var start = DateTime.UtcNow;
            try
            {
                if(_cache.TryGetValue("GitHub", out string? cachedData) && cachedData != null)
                {
                    return cachedData;
                }

                var response = await _httpClient.GetAsync("https://api.github.com/users/AgileActors");
                var result = await response.Content.ReadAsStringAsync();

                var duration = (DateTime.UtcNow - start).TotalMilliseconds;
                _statsService.RecordGitHub((long)duration);

                _cache.Set("GitHub", result, TimeSpan.FromSeconds(30));

                return result;
            }
            catch 
            {
                var duration = (DateTime.UtcNow - start).TotalMilliseconds;
                _statsService.RecordGitHub((long)duration);

                if (_cache.TryGetValue("GitHub", out string? fallback) && fallback != null)
                    return fallback;

                return "GitHub data not available";
            }
        }
    }
}
