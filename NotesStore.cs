using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace notatnik;

public sealed record Note(string Title, DateTime? Created, string Content)
{
    public string CreatedText => Created?.ToString(NotesStore.DateFormat, CultureInfo.InvariantCulture) ?? "";
    public bool HasCreated => Created is not null;
}

/// <summary>
/// Notatki są trzymane w zwykłym pliku Markdown (UTF-8), który da się czytać
/// i poprawiać w edytorze tekstu, a GitHub ładnie go wyświetla. Format:
///
///   # Notatki
///
///   ## Tytuł notatki
///   *2026-12-08 14:30*
///
///   Treść notatki...
///
///   ---
///
/// Najnowsze notatki są na górze pliku. Linia z datą jest opcjonalna
/// (ręcznie dopisane notatki nie muszą jej mieć).
/// </summary>
public sealed class NotesStore
{
    public const string FileName = "notatki.md";
    public const string DateFormat = "yyyy-MM-dd HH:mm";
    private const string Header = "# Notatki";
    private const string NoteHeadingPrefix = "## ";
    private const string Separator = "---";

    private static readonly Regex DateLine = new(@"^\*(\d{4}-\d{2}-\d{2} \d{2}:\d{2})\*$");

    // Bez BOM — czytelniej w edytorach i na GitHubie; polskie znaki zostają poprawnie zapisane.
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public string FilePath { get; }

    public NotesStore(string filePath) => FilePath = filePath;

    /// <summary>
    /// Plik leży w katalogu projektu (obok .csproj), żeby trafiał do repozytorium.
    /// Gdy aplikacja działa poza katalogiem projektu, plik ląduje obok programu.
    /// </summary>
    public static NotesStore CreateDefault()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.EnumerateFiles("*.csproj").Any())
                return new NotesStore(Path.Combine(dir.FullName, FileName));
            dir = dir.Parent;
        }
        return new NotesStore(Path.Combine(AppContext.BaseDirectory, FileName));
    }

    /// <summary>Wczytuje notatki w kolejności z pliku (najnowsze na górze).</summary>
    public List<Note> Load()
    {
        var notes = new List<Note>();
        if (!File.Exists(FilePath))
            return notes;

        var lines = SplitLines(File.ReadAllText(FilePath, Utf8));

        string? title = null;
        var body = new List<string>();
        foreach (var line in lines)
        {
            if (line.StartsWith(NoteHeadingPrefix, StringComparison.Ordinal))
            {
                if (title is not null)
                    notes.Add(ParseNote(title, body));
                title = line[NoteHeadingPrefix.Length..].Trim();
                body.Clear();
            }
            else if (title is not null)
            {
                body.Add(line);
            }
            // Wszystko przed pierwszym "## " (nagłówek pliku itp.) jest pomijane.
        }
        if (title is not null)
            notes.Add(ParseNote(title, body));

        return notes;
    }

    /// <summary>
    /// Dopisuje notatkę na górze listy. Plik jest za każdym razem czytany na nowo,
    /// a nowa notatka jest wstawiana do istniejącego tekstu — ręczne poprawki
    /// zrobione w edytorze (także przy otwartej aplikacji) nie są nadpisywane.
    /// </summary>
    public void Add(Note note)
    {
        string existing = File.Exists(FilePath) ? File.ReadAllText(FilePath, Utf8) : "";
        string nl = existing.Contains("\r\n") ? "\r\n" : "\n";

        var block = FormatNote(note, nl);

        string result;
        if (existing.Length == 0)
        {
            result = Header + nl + nl + block;
        }
        else
        {
            int insertAt = FindFirstNoteHeading(existing);
            if (insertAt >= 0)
            {
                result = existing[..insertAt] + block + nl + existing[insertAt..];
            }
            else
            {
                // Brak notatek w pliku — dopisz za tym, co już jest (np. za nagłówkiem).
                string head = existing.TrimEnd('\r', '\n');
                result = (head.Length > 0 ? head + nl + nl : "") + block;
            }
        }

        WriteAtomically(result);
    }

    private static string FormatNote(Note note, string nl)
    {
        var sb = new StringBuilder();
        string title = string.IsNullOrWhiteSpace(note.Title) ? "Bez tytułu" : note.Title.Trim();
        // Tytuł musi być jednoliniowy.
        title = string.Join(" ", SplitLines(title).Select(l => l.Trim()).Where(l => l.Length > 0));

        sb.Append(NoteHeadingPrefix).Append(title).Append(nl);
        if (note.Created is { } created)
            sb.Append('*').Append(created.ToString(DateFormat, CultureInfo.InvariantCulture)).Append('*').Append(nl);
        sb.Append(nl);

        string text = note.Content.Trim('\r', '\n');
        if (text.Trim().Length > 0)
        {
            foreach (var line in SplitLines(text))
                sb.Append(EscapeContentLine(line.TrimEnd())).Append(nl);
            // Pusta linia przed "---" jest konieczna — inaczej GitHub potraktowałby
            // ostatnią linię treści jako nagłówek.
            sb.Append(nl);
        }

        sb.Append(Separator).Append(nl);
        return sb.ToString();
    }

    private static Note ParseNote(string title, List<string> body)
    {
        int start = 0;
        int end = body.Count;

        // Pomiń puste linie na początku.
        while (start < end && string.IsNullOrWhiteSpace(body[start])) start++;

        DateTime? created = null;
        if (start < end)
        {
            var m = DateLine.Match(body[start].Trim());
            if (m.Success && DateTime.TryParseExact(m.Groups[1].Value, DateFormat,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
                created = dt;
                start++;
            }
        }

        // Pomiń puste linie i końcowy separator "---".
        while (end > start && string.IsNullOrWhiteSpace(body[end - 1])) end--;
        if (end > start && body[end - 1].Trim() == Separator) end--;
        while (end > start && string.IsNullOrWhiteSpace(body[end - 1])) end--;
        while (start < end && string.IsNullOrWhiteSpace(body[start])) start++;

        var content = string.Join("\n", body.Skip(start).Take(end - start).Select(UnescapeContentLine));
        return new Note(title.Length == 0 ? "Bez tytułu" : title, created, content);
    }

    // Linia treści zaczynająca się od "## " wyglądałaby jak początek nowej notatki,
    // więc zapisujemy ją jako "\## " (w Markdownie to po prostu tekst "## ").
    private static string EscapeContentLine(string line) =>
        line.StartsWith(NoteHeadingPrefix, StringComparison.Ordinal) ? "\\" + line : line;

    private static string UnescapeContentLine(string line) =>
        line.StartsWith("\\" + NoteHeadingPrefix, StringComparison.Ordinal) ? line[1..] : line;

    private static int FindFirstNoteHeading(string text)
    {
        int pos = 0;
        while (pos <= text.Length)
        {
            if (string.CompareOrdinal(text, pos, NoteHeadingPrefix, 0, NoteHeadingPrefix.Length) == 0)
                return pos;
            int next = text.IndexOf('\n', pos);
            if (next < 0) return -1;
            pos = next + 1;
        }
        return -1;
    }

    private static string[] SplitLines(string text) =>
        text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

    private void WriteAtomically(string content)
    {
        var dir = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        string tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, content, Utf8);
        File.Move(tmp, FilePath, overwrite: true);
    }
}
