using System;

namespace XprtzSeriesApi.Models;

public class ShowListResponse : ListResponse
{
    public List<Show> Shows { get; set; } = [];
}
