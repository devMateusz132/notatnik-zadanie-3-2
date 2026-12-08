using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace notatnik;

public sealed class Note
{
    public required string Date { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }

    public string Header => $"{Date} — {Title}";
}

/// <summary>
/// Zapis i odczyt notatek w pliku Markdown:
///
/// ## 2026-09-08 14:32 — Tytuł notatki
///
/// treść notatki
///
/// Najnowsza notatka jest na górze pliku, wpisy oddziela jedna pusta linia.
/// </summary>
public sealed class NotesStore
{
    public const string FileName = "notatki.md";
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private const string Dash = "—"; // —

    private static readonly Regex HeaderRegex =
        new(@"^## (\d{4}-\d{2}-\d{2} \d{2}:\d{2}) — (.+)$", RegexOptions.CultureInvariant);

    // UTF-8 bez BOM, żeby polskie znaki zostały polskimi znakami.
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public string FilePath { get; }

    public NotesStore(string filePath)
    {
        FilePath = filePath;
    }

    public static NotesStore ForProjectFolder() => new(Path.Combine(FindProjectDirectory(), FileName));

    /// <summary>Wczytuje notatki w kolejności z pliku (najnowsza pierwsza).</summary>
    public List<Note> Load()
    {
        var notes = new List<Note>();
        if (!File.Exists(FilePath))
            return notes;

        var lines = SplitLines(File.ReadAllText(FilePath, Encoding.UTF8));

        string? date = null, title = null;
        var body = new List<string>();

        void Flush()
        {
            if (date is not null && title is not null)
                notes.Add(new Note { Date = date, Title = title, Body = string.Join("\n", TrimEmptyLines(body)) });
            body.Clear();
        }

        foreach (var line in lines)
        {
            var match = HeaderRegex.Match(line);
            if (match.Success)
            {
                Flush();
                date = match.Groups[1].Value;
                title = match.Groups[2].Value;
            }
            else if (date is not null)
            {
                body.Add(line);
            }
        }
        Flush();
        return notes;
    }

    /// <summary>Dopisuje nową notatkę na górę pliku. Zwraca zapisaną notatkę.</summary>
    public Note Add(string title, string body, DateTime when)
    {
        var cleanTitle = NormalizeTitle(title);
        var bodyLines = NormalizeBody(body);

        if (cleanTitle.Length == 0)
            throw new ArgumentException("Tytuł nie może być pusty.");
        if (bodyLines.Count == 0)
            throw new ArgumentException("Treść nie może być pusta.");
        if (bodyLines.Any(l => HeaderRegex.IsMatch(l)))
            throw new ArgumentException("Linia treści nie może wyglądać jak nagłówek notatki (## RRRR-MM-DD GG:MM — …).");

        var date = when.ToString(DateFormat, CultureInfo.InvariantCulture);

        var existing = File.Exists(FilePath) ? File.ReadAllText(FilePath, Encoding.UTF8) : "";
        // Zachowujemy styl końców linii istniejącego pliku (np. po edycji w Notatniku Windows).
        var nl = existing.Contains("\r\n") ? "\r\n" : "\n";

        var entry = $"## {date} {Dash} {cleanTitle}{nl}{nl}{string.Join(nl, bodyLines)}";

        var rest = existing.TrimStart('﻿', '\r', '\n');
        string content;
        if (rest.Trim().Length == 0)
        {
            content = entry + nl;
        }
        else
        {
            content = entry + nl + nl + rest;
            if (!content.EndsWith('\n'))
                content += nl;
        }

        WriteAtomically(content);
        return new Note { Date = date, Title = cleanTitle, Body = string.Join("\n", bodyLines) };
    }

    private void WriteAtomically(string content)
    {
        var dir = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var tmp = FilePath + ".tmp";
        try
        {
            File.WriteAllText(tmp, content, Utf8NoBom);
            File.Move(tmp, FilePath, overwrite: true);
        }
        catch (Exception)
        {
            // Zapis się nie udał (np. notatki.md jest tylko do odczytu):
            // sprzątamy plik tymczasowy, żeby nie został na dysku, i przekazujemy błąd
            // do okna, które pokaże jego powód w StatusText.
            if (File.Exists(tmp))
                File.Delete(tmp);
            throw;
        }
    }

    private static string NormalizeTitle(string? title) =>
        Regex.Replace(title ?? "", @"[\r\n\t]+", " ").Trim();

    private static List<string> NormalizeBody(string? body) =>
        TrimEmptyLines(SplitLines(body ?? "").Select(l => l.TrimEnd()).ToList());

    private static List<string> SplitLines(string text) =>
        text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').ToList();

    private static List<string> TrimEmptyLines(IReadOnlyList<string> lines)
    {
        int start = 0, end = lines.Count;
        while (start < end && string.IsNullOrWhiteSpace(lines[start])) start++;
        while (end > start && string.IsNullOrWhiteSpace(lines[end - 1])) end--;
        return lines.Skip(start).Take(end - start).ToList();
    }

    /// <summary>
    /// Folder projektu (ten z notatnik.csproj). Ścieżka jest wpisywana do assembly przy kompilacji;
    /// awaryjnie szukamy pliku .csproj w górę od katalogu z exe.
    /// </summary>
    private static string FindProjectDirectory()
    {
        var fromBuild = typeof(NotesStore).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "ProjectDirectory")?.Value;
        if (!string.IsNullOrEmpty(fromBuild) && Directory.Exists(fromBuild))
            return fromBuild;

        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (dir.EnumerateFiles("*.csproj").Any())
                return dir.FullName;
        }
        return AppContext.BaseDirectory;
    }
}
