using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace notatnik;

public record Note(string Date, string Title, string Content);

/// <summary>
/// Zapis i odczyt notatek w pliku Markdown. Format wpisu:
///
///   ## 2026-09-08 14:32 — Tytuł notatki
///
///   treść notatki
///
/// Wpisy oddzielone pustą linią, najnowszy na górze pliku.
/// </summary>
public class NoteStore
{
    public const string FileName = "notatki.md";
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private const string Separator = " — ";

    // Nagłówek wpisu. Linie treści wyglądające jak nagłówek są zapisywane z dodatkowym
    // "\" na początku (EscapedHeader), żeby nie rozbiły pliku na fałszywe wpisy.
    private static readonly Regex Header =
        new(@"^## (\d{4}-\d{2}-\d{2} \d{2}:\d{2}) — (.*)$", RegexOptions.Compiled);
    private static readonly Regex EscapedHeader =
        new(@"^\\*## \d{4}-\d{2}-\d{2} \d{2}:\d{2} — ", RegexOptions.Compiled);

    // UTF-8 bez BOM, żeby polskie znaki zostały polskimi znakami.
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public string FilePath { get; }

    public NoteStore(string filePath) => FilePath = filePath;

    /// <summary>Plik notatki.md w folderze projektu (szuka katalogu z notatnik.csproj w górę od exe).</summary>
    public static NoteStore InProjectFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !dir.EnumerateFiles("*.csproj").Any())
            dir = dir.Parent;
        var folder = dir?.FullName ?? AppContext.BaseDirectory;
        return new NoteStore(Path.Combine(folder, FileName));
    }

    public List<Note> Load()
    {
        var notes = new List<Note>();
        if (!File.Exists(FilePath))
            return notes;

        var lines = Normalize(File.ReadAllText(FilePath, Utf8)).Split('\n');
        string? date = null, title = null;
        var body = new List<string>();

        void Flush()
        {
            if (date != null)
                notes.Add(new Note(date, title!, TrimBlankLines(body)));
            body.Clear();
        }

        foreach (var line in lines)
        {
            var m = Header.Match(line);
            if (m.Success)
            {
                Flush();
                date = m.Groups[1].Value;
                title = m.Groups[2].Value;
            }
            else if (date != null)
            {
                body.Add(EscapedHeader.IsMatch(line) ? line[1..] : line);
            }
        }
        Flush();
        return notes;
    }

    /// <summary>Dopisuje notatkę na górę pliku.</summary>
    public void Add(string title, string content, DateTime when)
    {
        title = Normalize(title).Replace('\n', ' ').Trim();
        var bodyLines = Normalize(content).Split('\n')
            .Select(l => EscapedHeader.IsMatch(l) ? "\\" + l : l)
            .ToList();
        var body = TrimBlankLines(bodyLines);
        var date = when.ToString(DateFormat, CultureInfo.InvariantCulture);

        var entry = new StringBuilder()
            .Append("## ").Append(date).Append(Separator).Append(title).Append('\n')
            .Append('\n')
            .Append(body).Append('\n')
            .ToString();

        var existing = File.Exists(FilePath)
            ? Normalize(File.ReadAllText(FilePath, Utf8)).Trim('\n')
            : "";

        var text = existing.Length == 0 ? entry : entry + "\n" + existing + "\n";
        File.WriteAllText(FilePath, text, Utf8);
    }

    private static string Normalize(string s) => s.Replace("\r\n", "\n").Replace('\r', '\n');

    private static string TrimBlankLines(List<string> lines)
    {
        int start = 0, end = lines.Count;
        while (start < end && string.IsNullOrWhiteSpace(lines[start])) start++;
        while (end > start && string.IsNullOrWhiteSpace(lines[end - 1])) end--;
        return string.Join("\n", lines.Skip(start).Take(end - start));
    }
}
