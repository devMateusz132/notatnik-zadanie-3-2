using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "notatnik");

    private static readonly string DataFile = Path.Combine(DataDirectory, "notes.json");

    private List<Note> _notes = new();

    // Blokuje obsługę SelectionChanged podczas programowego odświeżania listy.
    private bool _suppressSelectionChanged;

    public MainWindow()
    {
        InitializeComponent();
        LoadNotes();
        RefreshList(null);
    }

    private void LoadNotes()
    {
        _notes = new List<Note>();

        if (!File.Exists(DataFile))
            return;

        try
        {
            var json = File.ReadAllText(DataFile, Encoding.UTF8);
            _notes = JsonSerializer.Deserialize<List<Note>>(json, JsonOptions) ?? new List<Note>();
            // Pomiń ewentualne wpisy null w tablicy.
            _notes.RemoveAll(n => n is null);
        }
        catch (JsonException ex)
        {
            _notes = new List<Note>();
            ShowMessage($"Plik z notatkami jest uszkodzony ({DataFile}): {ex.Message} " +
                        "Rozpoczęto z pustą listą; plik zostanie nadpisany dopiero przy zapisie.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _notes = new List<Note>();
            ShowMessage($"Nie udało się wczytać notatek ({DataFile}): {ex.Message}");
        }
    }

    /// <summary>Zapisuje wszystkie notatki do pliku. Zwraca false, gdy zapis się nie powiódł.</summary>
    private bool SaveNotes()
    {
        var tempFile = DataFile + ".tmp";
        try
        {
            Directory.CreateDirectory(DataDirectory);
            var json = JsonSerializer.Serialize(_notes, JsonOptions);
            File.WriteAllText(tempFile, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            File.Move(tempFile, DataFile, overwrite: true);
            return true;
        }
        catch (Exception ex)
        {
            ShowMessage($"Błąd zapisu pliku ({DataFile}): {ex.Message}");
            try
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
            catch
            {
                // Ignorujemy – plik tymczasowy nie wpływa na dane.
            }
            return false;
        }
    }

    private void RefreshList(Note? toSelect)
    {
        _suppressSelectionChanged = true;
        try
        {
            NotesList.ItemsSource = _notes
                .OrderByDescending(n => n.ModifiedAt)
                .ToList();
            NotesList.SelectedItem = toSelect;
        }
        finally
        {
            _suppressSelectionChanged = false;
        }
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        DeleteButton.IsEnabled = NotesList.SelectedItem is Note;
    }

    private void ShowMessage(string message)
    {
        StatusText.Text = message;
        StatusText.IsVisible = true;
    }

    private void ClearMessage()
    {
        StatusText.Text = string.Empty;
        StatusText.IsVisible = false;
    }

    private void ClearEditor()
    {
        TitleBox.Text = string.Empty;
        ContentBox.Text = string.Empty;
    }

    private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        UpdateButtons();
        if (_suppressSelectionChanged)
            return;

        if (NotesList.SelectedItem is Note note)
        {
            TitleBox.Text = note.Title;
            ContentBox.Text = note.Content;
        }
    }

    private void NewButton_Click(object? sender, RoutedEventArgs e)
    {
        NotesList.SelectedItem = null;
        ClearEditor();
        TitleBox.Focus();
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var title = (TitleBox.Text ?? string.Empty).Trim();
        if (title.Length == 0)
        {
            ShowMessage("Tytuł jest wymagany");
            return;
        }

        var content = ContentBox.Text ?? string.Empty;
        var now = DateTime.Now;

        Note note;
        if (NotesList.SelectedItem is Note selected)
        {
            note = selected;
            note.Title = title;
            note.Content = content;
            note.ModifiedAt = now;
        }
        else
        {
            note = new Note
            {
                Id = Guid.NewGuid(),
                Title = title,
                Content = content,
                CreatedAt = now,
                ModifiedAt = now
            };
            _notes.Add(note);
        }

        TitleBox.Text = title;
        RefreshList(note);

        if (SaveNotes())
            ClearMessage();
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (NotesList.SelectedItem is not Note selected)
            return;

        _notes.Remove(selected);
        ClearEditor();
        RefreshList(null);

        if (SaveNotes())
            ClearMessage();
    }
}
