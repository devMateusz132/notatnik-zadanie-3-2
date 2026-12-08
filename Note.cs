using System;

namespace notatnik;

public sealed record Note(DateTime Created, string Title, string Content)
{
    public string CreatedText => Created.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture);
}
