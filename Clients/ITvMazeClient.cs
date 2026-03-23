using XprtzSeriesApi.Clients.Models;

namespace XprtzSeriesApi.Clients;

public interface ITvMazeClient
{
    Task<List<TvMazeShow>> GetShowsAsync(int page, CancellationToken token);
}