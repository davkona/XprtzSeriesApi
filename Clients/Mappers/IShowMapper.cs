using XprtzSeriesApi.Clients.Models;
using XprtzSeriesApi.Models;

namespace XprtzSeriesApi.Clients.Mappers;

public interface IShowMapper
{
    Show ToShow(TvMazeShow tvMazeShow);
}
