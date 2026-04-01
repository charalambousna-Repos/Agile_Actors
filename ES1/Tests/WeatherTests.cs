using ES1.Services;
using ES1.Services.Weather;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace ES1.Tests
{
    public class WeatherTests
    {
        [Fact]
        public async Task GetWeather_Cache_HappyPath()
        {
            // Arrange
            var cache = new MemoryCache(new MemoryCacheOptions());
            cache.Set("weather", "{\"weather\":\"sunny\"}", TimeSpan.FromSeconds(30));

            var httpClient = new HttpClient();
            var statsService = new Mock<StatsService>();
            var configuration = new ConfigurationManager();

            var service = new WeatherService(httpClient, statsService.Object, cache, configuration);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            Assert.Equal("{\"weather\":\"sunny\"}", result);
        }

        [Fact]
        public async Task GetWeather_NoCache_HappyPath()
        {
            // Arrange
            var cache = new MemoryCache(new MemoryCacheOptions());

            var httpClient = new HttpClient();
            var statsService = new Mock<StatsService>();
            var configuration = new ConfigurationManager();

            var service = new WeatherService(httpClient, statsService.Object, cache, configuration);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        [Fact]
        public async Task GetWeatherAsync_UnHappyPath()
        {
            // Arrange

            var cache = new MemoryCache(new MemoryCacheOptions());

            var handler = new MockHttpMessageHandler();
            handler.Response = null;

            var httpClient = new HttpClient(handler);
            var statsService = new Mock<StatsService>();
            var configuration = new ConfigurationManager();

            var service = new WeatherService(httpClient, statsService.Object, cache, configuration);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            Assert.Equal("Weather data not available", result);
        }


        public class MockHttpMessageHandler : HttpMessageHandler
        {
            public HttpResponseMessage? Response { get; set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                if (Response == null)
                    throw new HttpRequestException("API is not available this moment.");

                return Task.FromResult(Response);
            }
        }
    }
}
