using ES1.Services;
using ES1.Services.News;
using ES1.Services.Weather;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace ES1.Tests
{
    public class NewsTests
    {
        [Fact]
        public async Task GetNews_Cache_HappyPath()
        {
            // Arrange
            var cache = new MemoryCache(new MemoryCacheOptions());
            cache.Set("News", "{\"News\":\"War all over the place!\"}", TimeSpan.FromSeconds(30));

            var httpClient = new HttpClient();
            var statsService = new Mock<StatsService>();
            var configuration = new ConfigurationManager();

            var service = new NewsService(httpClient, statsService.Object, cache, configuration);

            // Act
            var result = await service.GetNewsAsync();

            // Assert
            Assert.Equal("{\"News\":\"War all over the place!\"}", result);
        }

        [Fact]
        public async Task GetNews_NoCache_HappyPath()
        {
            // Arrange
            var cache = new MemoryCache(new MemoryCacheOptions());

            var httpClient = new HttpClient();
            var statsService = new Mock<StatsService>();
            var configuration = new ConfigurationManager();

            var service = new NewsService(httpClient, statsService.Object, cache, configuration);

            // Act
            var result = await service.GetNewsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        [Fact]
        public async Task GetNewsAsync_UnHappyPath()
        {
            // Arrange
            var cache = new MemoryCache(new MemoryCacheOptions());

            var handler = new MockHttpMessageHandler();
            handler.Response = null;

            var httpClient = new HttpClient(handler);
            var statsService = new Mock<StatsService>();
            var configuration = new ConfigurationManager();

            var service = new NewsService(httpClient, statsService.Object, cache, configuration);

            // Act
            var result = await service.GetNewsAsync();

            // Assert
            Assert.Equal("News data not available", result);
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
