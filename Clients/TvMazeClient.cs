using XprtzSeriesApi.Clients.Models;

namespace XprtzSeriesApi.Clients;

public class TvMazeClient : ITvMazeClient
{
    private readonly HttpClient _httpClient;

    public TvMazeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TvMazeShow>> GetShowsAsync(int page, CancellationToken token)
    {
        try
        {
            List<TvMazeShow> shows = await _httpClient.GetFromJsonAsync<List<TvMazeShow>>(
                $"/shows?page={page}",
                token);
            
            return shows;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to fetch shows {ex}");
            throw;
        }
    }
}