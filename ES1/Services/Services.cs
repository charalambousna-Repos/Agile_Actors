using ES1.Models;

namespace ES1.Services
{
    public interface IAggregationService
    {
        Task<Response> GetAggregatedData();
    }
}
