namespace XprtzSeriesApi.Models;

public class ScraperMetaData
{
    public int Id { get; set; }
    public int LastFetchedPage { get; set; }
    public int LastFetchedShowId { get; set; }
    public DateTime LastFetchDate { get; set; }
}
