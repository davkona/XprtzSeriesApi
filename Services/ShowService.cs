using XprtzSeriesApi.Data;
using XprtzSeriesApi.Mappers;
using XprtzSeriesApi.Models;
using Microsoft.EntityFrameworkCore;
using XprtzSeriesApi.Controllers;

namespace XprtzSeriesApi.Services;

public class ShowService : IShowService
{
    private const int pageSize = 100;
    private readonly AppDbContext _context;

    public ShowService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ShowListResponse> GetAllAsync(int page, DateOnly? premiered)
    {
        DateOnly premieredDate = premiered ?? DateOnly.MinValue;

        List<Show> shows = await _context.Shows
            .Include(s => s.Genres)
            .Where(s => s.Premiered >= premieredDate)
            .OrderBy(s => s.Id)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new ShowListResponse()
        {
            Page = page,
            NumberOfRecords = shows.Count,
            Shows = shows
        };
    }

    public async Task<Show?> GetAsync(int id)
    {
        return await _context.Shows
            .Include(s => s.Genres)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Show> CreateAsync(ShowDTO showDto, CancellationToken cancellationToken)
    {
        var show = ShowMapper.ToShow(showDto);
        show.Genres = await GetGenres(showDto, cancellationToken);

        _context.Shows.Add(show);
        await _context.SaveChangesAsync();
        return show;
    }

    public async Task<bool> UpdateAsync(int id, Show show)
    {
        var existing = await _context.Shows
            .Include(s => s.Genres)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (existing == null)
        {
            return false;
        }

        UpdateFields(existing, show);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var show = await _context.Shows.FindAsync(id);

        if (show == null)
        {
            return false;
        }
        _context.Shows.Remove(show);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Genre>> GetGenresAsync()
    {
        var genres = await _context.Genres.ToListAsync();
        return genres;
    }

    public async Task<List<Show>> GetByNameAsync(string name)
    {
        List<Show> shows = [.. _context.Shows.Where(s => s.Name.Contains(name))];
        return shows;
    }

    private static void UpdateFields(Show existing, Show updated)
    {
        existing.Name = updated.Name;
        existing.Language = updated.Language;
        existing.Premiered = updated.Premiered;
        existing.Summary = updated.Summary;
        existing.Genres = updated.Genres;
    }

    private async Task<List<Genre>> GetGenres(ShowDTO showDto, CancellationToken cancellationToken)
    {
        if (showDto.Genres == null || showDto.Genres.Count == 0)
        {
            return [];
        }

        Dictionary<string, Genre> existingGenres = await _context.Genres
        .ToDictionaryAsync(g => g.Name, g => g, cancellationToken: cancellationToken);
        
        List<string> providedGenreNames = showDto.Genres;
        List<string> newGenreNames = [.. providedGenreNames.Where(n => !existingGenres.ContainsKey(n))];

        foreach (var name in newGenreNames)
        {
            var newGenre = new Genre { Name = name };
            existingGenres[name] = newGenre;
            _context.Genres.Add(newGenre);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return [.. providedGenreNames.Select(k => existingGenres[k])];
    }
}