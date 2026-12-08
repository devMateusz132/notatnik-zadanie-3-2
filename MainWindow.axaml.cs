using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly NoteStorage _storage = new();
    private readonly ObservableCollection<Note> _notes = new();

    // Notatka aktualnie edytowana (null = nowa, jeszcze niezapisana).
    private Note? _current;

    public MainWindow()
    {
        InitializeComponent();
        NotesList.ItemsSource = _notes;
        LoadNotes();
    }

    private void LoadNotes()
    {
        try
        {
            foreach (var note in _storage.Load().OrderByDescending(n => n.SavedAt))
                _notes.Add(note);
            StatusText.Text = $"Wczytano notatek: {_notes.Count}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się wczytać notatek: {ex.Message}";
        }
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleBox.Text?.Trim() ?? "";
        var content = ContentBox.Text ?? "";

        if (title.Length == 0)
        {
            StatusText.Text = "Podaj tytuł notatki.";
            TitleBox.Focus();
            return;
        }

        var note = _current ?? new Note();
        var previous = (note.Title, note.Content, note.SavedAt);
        note.Title = title;
        note.Content = content;
        note.SavedAt = DateTime.Now;

        // Najnowsza notatka na górze listy.
        var updated = _notes.Where(n => n != note).Prepend(note).ToList();

        try
        {
            _storage.Save(updated);
        }
        catch (Exception ex)
        {
            (note.Title, note.Content, note.SavedAt) = previous;
            StatusText.Text = $"Błąd zapisu: {ex.Message}";
            return;
        }

        _current = note;
        _notes.Remove(note);
        _notes.Insert(0, note);
        NotesList.SelectedItem = note;
        StatusText.Text = $"Zapisano „{note.Title}” ({note.SavedAtText})";
    }

    private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NotesList.SelectedItem is not Note note || note == _current)
            return;

        _current = note;
        TitleBox.Text = note.Title;
        ContentBox.Text = note.Content;
        StatusText.Text = "";
    }

    private void NewButton_Click(object? sender, RoutedEventArgs e)
    {
        _current = null;
        NotesList.SelectedItem = null;
        TitleBox.Text = "";
        ContentBox.Text = "";
        StatusText.Text = "";
        TitleBox.Focus();
    }
}
