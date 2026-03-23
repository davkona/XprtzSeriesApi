using XprtzSeriesApi.Clients.Models;
using XprtzSeriesApi.Clients.Translators;
using XprtzSeriesApi.Models;

namespace XprtzSeriesApi.Clients.Mappers;

public class ShowMapper : IShowMapper
{
    public Show ToShow(TvMazeShow tvMazeShow)
    {
        Show result;

        try
        {
            result = new()
            {
                Name = tvMazeShow.name,
                Language = LanguageTranslator.Translate(tvMazeShow.language),
                Premiered = DateOnly.TryParse(tvMazeShow.premiered, out DateOnly premiered) ? premiered : null,
                Summary = tvMazeShow.summary
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception while mapping show {ex}");
            throw;
        }
        return result;
    }
}
