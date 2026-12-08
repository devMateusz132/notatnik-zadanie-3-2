using System;
using System.Text.Json.Serialization;

namespace notatnik;

public class Note
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime SavedAt { get; set; } = DateTime.Now;

    [JsonIgnore]
    public string SavedAtText => SavedAt.ToString("yyyy-MM-dd HH:mm");
}
