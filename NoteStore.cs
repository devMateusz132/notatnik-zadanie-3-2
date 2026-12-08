using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace notatnik;

/// <summary>
/// Zapis i odczyt notatek w jednym pliku Markdown (notatki.md w folderze projektu).
/// Format wpisu:
///   ## yyyy-MM-dd HH:mm — Tytuł
///   (pusta linia)
///   treść (może mieć kilka linii)
/// Między wpisami pusta linia, najnowszy wpis na górze pliku.
/// </summary>
public sealed class NoteStore
{
    private const string FileName = "notatki.md";
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private const string Dash = "—"; // pauza "—"

    // UTF-8 bez BOM - polskie znaki zostają polskimi znakami.
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private static readonly Regex HeaderRegex =
        new(@"^## (\d{4}-\d{2}-\d{2} \d{2}:\d{2}) " + Dash + " (.*)$", RegexOptions.Compiled);

    public string FilePath { get; }

    public NoteStore(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(FindProjectDirectory(), FileName);
    }

    /// <summary>Wczytuje notatki w kolejności z pliku (najnowsze pierwsze).</summary>
    public List<Note> Load()
    {
        var notes = new List<Note>();
        if (!File.Exists(FilePath))
            return notes;

        var lines = NormalizeNewLines(File.ReadAllText(FilePath, Utf8)).Split('\n');

        DateTime? date = null;
        string title = "";
        var body = new List<string>();

        void Flush()
        {
            if (date is null) return;
            notes.Add(new Note(date.Value, title, TrimBlankLines(body)));
            body.Clear();
        }

        foreach (var line in lines)
        {
            var m = HeaderRegex.Match(line);
            if (m.Success &&
                DateTime.TryParseExact(m.Groups[1].Value, DateFormat, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var parsed))
            {
                Flush();
                date = parsed;
                title = m.Groups[2].Value.Trim();
            }
            else if (date is not null)
            {
                body.Add(line);
            }
        }
        Flush();

        return notes;
    }

    /// <summary>Dopisuje notatkę na górze pliku.</summary>
    public Note Add(string title, string content)
    {
        var note = new Note(DateTime.Now, CleanTitle(title), TrimBlankLines(NormalizeNewLines(content).Split('\n')));

        var entry = $"## {note.CreatedText} {Dash} {note.Title}\n\n{note.Content}\n";

        var existing = File.Exists(FilePath)
            ? NormalizeNewLines(File.ReadAllText(FilePath, Utf8)).TrimStart('\n')
            : "";

        var text = existing.Length == 0 ? entry : entry + "\n" + existing;

        // Zapis przez plik tymczasowy, żeby błąd w trakcie zapisu nie uszkodził istniejących notatek.
        var tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, text, Utf8);
        File.Move(tmp, FilePath, overwrite: true);

        return note;
    }

    private static string CleanTitle(string title) =>
        string.Join(' ', NormalizeNewLines(title).Split('\n', StringSplitOptions.RemoveEmptyEntries)).Trim();

    private static string NormalizeNewLines(string s) => s.Replace("\r\n", "\n").Replace('\r', '\n');

    private static string TrimBlankLines(IEnumerable<string> lines)
    {
        var list = lines.Select(l => l.TrimEnd()).ToList();
        while (list.Count > 0 && list[0].Length == 0) list.RemoveAt(0);
        while (list.Count > 0 && list[^1].Length == 0) list.RemoveAt(list.Count - 1);
        return string.Join('\n', list);
    }

    /// <summary>
    /// Szuka folderu projektu (z plikiem .csproj), idąc w górę od katalogu z plikiem wykonywalnym
    /// (np. bin/Debug/net11.0). Gdy go nie znajdzie, używa katalogu aplikacji.
    /// </summary>
    private static string FindProjectDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.EnumerateFiles("notatnik.csproj").Any())
                return dir.FullName;
            dir = dir.Parent;
        }
        return AppContext.BaseDirectory;
    }
}
