using XprtzSeriesApi.Clients;
using XprtzSeriesApi.Clients.Mappers;
using XprtzSeriesApi.Clients.Models;
using XprtzSeriesApi.Data;
using XprtzSeriesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace XprtzSeriesApi.Services;

public class TvMazeImportService : BackgroundService
{
    private readonly ITvMazeClient _apiClient;
    private readonly IShowMapper _mapper;
    private readonly IServiceProvider _services;

    public TvMazeImportService(
        ITvMazeClient apiClient,
        IShowMapper mapper,
        IServiceProvider services)
    {
        _apiClient = apiClient;
        _mapper = mapper;
        _services = services;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await RunImport(stoppingToken);
            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }

    private async Task RunImport(CancellationToken token)
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var scraperMeta = db.ScraperMetaDatas
        .OrderByDescending(record => record.Id)
        .FirstOrDefault();

        if (scraperMeta == null)
        {
            scraperMeta = new()
            {
                Id = 0,
                LastFetchDate = DateTime.Now,
                LastFetchedPage = 0,
                LastFetchedShowId = 0,
            };
            db.ScraperMetaDatas.Add(scraperMeta);
        }

        Dictionary<string, Genre> existingGenres = await db.Genres
        .ToDictionaryAsync(g => g.Name, g => g, cancellationToken: token);

        while (true)
        {
            List<TvMazeShow> tvMazeShows = await _apiClient.GetShowsAsync(scraperMeta.LastFetchedPage, token);

            if (tvMazeShows.Count == 0)
            {
                break;
            }

            await UpdateGenres(tvMazeShows, existingGenres, db);
            
            List<Show> shows = [];

            foreach(var tvMazeShow in tvMazeShows.Where(show => show.id > scraperMeta.LastFetchedShowId))
            {
                var show = _mapper.ToShow(tvMazeShow);
                show.Genres = [..tvMazeShow.genres?.Select(name => existingGenres[name])];
                shows.Add(show);
            }

            db.Shows.AddRange(shows);
            UpdateMeta(scraperMeta, tvMazeShows.Last().id);
            await db.SaveChangesAsync(token);
            await Task.Delay(TimeSpan.FromSeconds(1), token);
        }
    }

    private static void UpdateMeta(ScraperMetaData meta, int lastShowId)
    {
        meta.LastFetchedPage++;
        meta.LastFetchedShowId = lastShowId;
        meta.LastFetchDate = DateTime.Now;
    }

    private static async Task UpdateGenres(
        List<TvMazeShow> tvMazeShows,
        Dictionary<string, Genre> existingGenres,
        AppDbContext db)
    {
        List<string> allGenreNames = [.. tvMazeShows
        .SelectMany(s => s.genres ?? [])
        .Distinct()];

        List<string> newGenreNames = [.. allGenreNames.Where(n => !existingGenres.ContainsKey(n))];
    
        if (newGenreNames.Count == 0)
        {
            return;
        }

        foreach (var name in newGenreNames)
        {
            var newGenre = new Genre { Name = name };
            existingGenres[name] = newGenre;
            db.Genres.Add(newGenre);
        }
    }
}