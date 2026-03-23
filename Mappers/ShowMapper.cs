using System;
using XprtzSeriesApi.Models;

namespace XprtzSeriesApi.Mappers;

public class ShowMapper
{
    public static Show ToShow(ShowDTO show)
    {
        return new()
        {
            Name = show.Name,
            Language = show.Language,
            Premiered = show.Premiered,
            Summary = show.Summary
        };
    }
}
