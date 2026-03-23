using System.Text.Json.Serialization;

namespace XprtzSeriesApi.Models;

public class Show {
    public int Id { get; set; }
    public string? Name { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public LanguageEnum? Language { get; set; }
    public DateOnly? Premiered { get; set; }
    public List<Genre>? Genres { get; set; }
    public string? Summary { get; set; }
}

public class Genre {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [JsonIgnore]
    public List<Show>? Shows { get; set; }
}
