using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace notatnik;

/// <summary>Zapis i odczyt notatek z pliku JSON w katalogu danych aplikacji.</summary>
public class NoteStorage
{
    public string FilePath { get; }

    public NoteStorage(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "notatnik",
            "notatki.json");
    }

    public List<Note> Load()
    {
        if (!File.Exists(FilePath))
            return new List<Note>();

        var json = File.ReadAllText(FilePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Note>();

        return JsonSerializer.Deserialize(json, NoteJsonContext.Default.ListNote) ?? new List<Note>();
    }

    public void Save(IEnumerable<Note> notes)
    {
        var dir = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(new List<Note>(notes), NoteJsonContext.Default.ListNote);

        // Zapis przez plik tymczasowy, żeby przerwany zapis nie uszkodził istniejących notatek.
        var tempPath = FilePath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, FilePath, overwrite: true);
    }
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(List<Note>))]
internal partial class NoteJsonContext : JsonSerializerContext
{
}
