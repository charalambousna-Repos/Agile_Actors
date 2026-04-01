using Microsoft.Extensions.Caching.Memory;

namespace ES1.Services.News
{
    public class NewsService
    {
        private readonly HttpClient _httpClient;
        private readonly StatsService _statsService;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;

        public NewsService(HttpClient httpClient, StatsService statsService, IMemoryCache cache, IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _statsService = statsService ?? throw new ArgumentNullException(nameof(statsService));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<string> GetNewsAsync()
        {
            var start = DateTime.UtcNow;
            var key = _configuration["Keys:News"];

            try 
            { 
                if (_cache.TryGetValue("News", out string? cachedData) && cachedData != null)
                {
                    return cachedData;
                }

                var url = $"https://newsapi.org/v2/top-headlines/sources?apiKey={key}";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();

                var duration = (DateTime.UtcNow - start).TotalMilliseconds;
                _statsService.RecordNews((long)duration);

                _cache.Set("News", result, TimeSpan.FromSeconds(30));

                return result;
            }
            catch 
            {
                var duration = (DateTime.UtcNow - start).TotalMilliseconds;
                _statsService.RecordNews((long)duration);

                if (_cache.TryGetValue("News", out string? fallback) && fallback != null)
                    return fallback;

                return "News data not available"; 
            }
        }
    }
}
