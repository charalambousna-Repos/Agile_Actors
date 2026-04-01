using ES1.Services;
using ES1.Services.Github;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace ES1.Tests
{
    public class GitHubTests
    {
        [Fact]
        public async Task GetGitHub_Cache_HappyPath()
        {
            // Arrange
            var cache = new MemoryCache(new MemoryCacheOptions());
            cache.Set("GitHub", "{\"GitHub\":\"Who wants to make a commit?\"}", TimeSpan.FromSeconds(30));

            var httpClient = new HttpClient();
            var statsService = new Mock<StatsService>();

            var service = new GithubService(httpClient, statsService.Object, cache);

            // Act
            var result = await service.GetGitHubAsync();

            // Assert
            Assert.Equal("{\"GitHub\":\"Who wants to make a commit?\"}", result);
        }

        [Fact]
        public async Task GetGitHub_NoCache_HappyPath()
        {
            // Arrange
            var cache = new MemoryCache(new MemoryCacheOptions());

            var httpClient = new HttpClient();
            var statsService = new Mock<StatsService>();

            var service = new GithubService(httpClient, statsService.Object, cache);

            // Act
            var result = await service.GetGitHubAsync();

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        [Fact]
        public async Task GetGitHubAsync_UnHappyPath()
        {
            // Arrange

            var cache = new MemoryCache(new MemoryCacheOptions());

            var handler = new MockHttpMessageHandler();
            handler.Response = null;

            var httpClient = new HttpClient(handler);
            var statsService = new Mock<StatsService>();

            var service = new GithubService(httpClient, statsService.Object, cache);

            // Act
            var result = await service.GetGitHubAsync();

            // Assert
            Assert.Equal("GitHub data not available", result);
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
