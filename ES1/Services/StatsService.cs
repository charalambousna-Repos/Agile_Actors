namespace ES1.Services
{
    public class StatsService
    {
        private int _weatherCount = 0;
        private long _weatherTime = 0;

        private int _githubCount = 0;
        private long _githubTime = 0;

        private int _newsCount = 0;
        private long _newsTime = 0;

        public void RecordWeather(long time)
        {
            _weatherCount++;
            _weatherTime += time;
        }

        public void RecordGitHub(long time)
        {
            _githubCount++;
            _githubTime += time;
        }

        public void RecordNews(long time)
        {
            _newsCount++;
            _newsTime += time;
        }

        public object GetStats()
        {
            return new
            {
                Weather = new
                {
                    TotalRequests = _weatherCount,
                    AverageMs = _weatherCount == 0 ? 0 : _weatherTime / _weatherCount
                },
                GitHub = new
                {
                    TotalRequests = _githubCount,
                    AverageMs = _githubCount == 0 ? 0 : _githubTime / _githubCount
                },
                News = new
                {
                    TotalRequests = _newsCount,
                    AverageMs = _newsCount == 0 ? 0 : _newsTime / _newsCount
                }
            };
        }
    }
}
