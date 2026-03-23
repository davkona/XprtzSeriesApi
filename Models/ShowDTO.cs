using System;
using System.Text.Json.Serialization;

namespace XprtzSeriesApi.Models;

public class ShowDTO
{
    public string? Name { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public LanguageEnum? Language { get; set; }
    public DateOnly? Premiered { get; set; }
    public List<string>? Genres { get; set; }
    public string? Summary { get; set; }
}
