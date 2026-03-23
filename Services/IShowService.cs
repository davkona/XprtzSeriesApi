using XprtzSeriesApi.Models;

namespace XprtzSeriesApi.Services;

public interface IShowService
{
    Task<ShowListResponse> GetAllAsync(int page, DateOnly? premiered);
    Task<Show?> GetAsync(int id);
    Task<List<Show>> GetByNameAsync(string name);
    Task<Show> CreateAsync(ShowDTO showDto, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, Show show);
    Task<bool> DeleteAsync(int id);
    Task<List<Genre>> GetGenresAsync();
}
