using Microsoft.Extensions.Caching.Memory;

namespace ES1.Services.Weather
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly StatsService _statsService;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;

        public WeatherService(HttpClient httpClient, StatsService statsService, IMemoryCache cache, IConfiguration configuration)
        {
            _httpClient = httpClient  ?? throw new ArgumentNullException(nameof(httpClient));
            _statsService = statsService ?? throw new ArgumentNullException(nameof(statsService));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }


        public async Task<string> GetWeatherAsync()
        {
            var start = DateTime.UtcNow;
            var key = _configuration["Keys:Weather"];

            try
            {
                if (_cache.TryGetValue("weather", out string? cachedData) && cachedData != null)
                {
                    return cachedData;
                }

                var url = $"https://api.openweathermap.org/data/2.5/weather?q=Athens&appid={key}&units=metric";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();

                var duration = (DateTime.UtcNow - start).TotalMilliseconds;
                _statsService.RecordWeather((long)duration);

                _cache.Set("weather", result, TimeSpan.FromSeconds(30));

                return result;
            }
            catch 
            {
                var duration = (DateTime.UtcNow - start).TotalMilliseconds;
                _statsService.RecordWeather((long)duration);

                if (_cache.TryGetValue("weather", out string? fallback) && fallback != null)
                    return fallback;

                return "Weather data not available"; 
            }
        }
    }
}
