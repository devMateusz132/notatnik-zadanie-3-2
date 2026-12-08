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
/// Zapis i odczyt notatek z pliku notatki.md w formacie:
///
/// ## 2026-09-08 14:32 — Tytuł notatki
///
/// treść notatki
///
/// Najnowsza notatka jest na górze pliku, wpisy oddziela pusta linia.
/// </summary>
public class NoteStore
{
    private const string FileName = "notatki.md";
    private const string DateFormat = "yyyy-MM-dd HH:mm";

    // UTF-8 bez BOM — polskie znaki zostają polskimi znakami.
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private static readonly Regex HeaderRegex =
        new(@"^## (\d{4}-\d{2}-\d{2} \d{2}:\d{2}) — (.*)$", RegexOptions.Compiled);

    public string FilePath { get; }

    public NoteStore() : this(Path.Combine(FindProjectDirectory(), FileName)) { }

    public NoteStore(string filePath) => FilePath = filePath;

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
            var m = HeaderRegex.Match(line);
            if (m.Success)
            {
                Flush();
                date = m.Groups[1].Value;
                title = m.Groups[2].Value;
            }
            else if (date != null)
            {
                body.Add(line);
            }
        }
        Flush();

        return notes;
    }

    public Note Add(string title, string content)
    {
        title = Regex.Replace(title, @"\s*[\r\n]+\s*", " ").Trim();
        content = TrimBlankLines(Normalize(content).Split('\n').Select(l => l.TrimEnd()).ToList());

        var note = new Note(DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture), title, content);

        var entry = $"## {note.Date} — {note.Title}";
        if (content.Length > 0)
            entry += "\n\n" + content;

        var existing = File.Exists(FilePath)
            ? Normalize(File.ReadAllText(FilePath, Utf8)).Trim('\n')
            : "";

        var text = existing.Length > 0
            ? entry + "\n\n" + existing + "\n"
            : entry + "\n";

        File.WriteAllText(FilePath, text, Utf8);
        return note;
    }

    private static string Normalize(string text) =>
        text.TrimStart('﻿').Replace("\r\n", "\n").Replace('\r', '\n');

    private static string TrimBlankLines(List<string> lines)
    {
        int start = 0, end = lines.Count;
        while (start < end && string.IsNullOrWhiteSpace(lines[start])) start++;
        while (end > start && string.IsNullOrWhiteSpace(lines[end - 1])) end--;
        return string.Join("\n", lines.Skip(start).Take(end - start));
    }

    /// <summary>
    /// Szuka folderu projektu (tego z plikiem .csproj), idąc w górę od katalogu
    /// z plikiem wykonywalnym (bin/Debug/netX.0/...). Gdy go nie znajdzie,
    /// używa bieżącego katalogu roboczego.
    /// </summary>
    private static string FindProjectDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (dir.EnumerateFiles("*.csproj").Any())
                return dir.FullName;
            dir = dir.Parent;
        }
        return Directory.GetCurrentDirectory();
    }
}
