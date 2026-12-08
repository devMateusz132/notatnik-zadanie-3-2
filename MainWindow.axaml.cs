using System;
using System.Collections.ObjectModel;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly NoteStore _store = NoteStore.InProjectFolder();
    private readonly ObservableCollection<Note> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        NotesList.ItemsSource = _notes;
        ReloadNotes();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        var title = TitleBox.Text?.Trim() ?? "";
        var content = ContentBox.Text ?? "";

        if (title.Length == 0 || content.Trim().Length == 0)
        {
            StatusText.Text = "Podaj tytuł i treść notatki.";
            return;
        }

        try
        {
            _store.Add(title, content, DateTime.Now);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
            return;
        }

        TitleBox.Text = "";
        ContentBox.Text = "";
        StatusText.Text = $"Zapisano do {_store.FilePath}";
        ReloadNotes();
        TitleBox.Focus();
    }

    private void ReloadNotes()
    {
        _notes.Clear();
        try
        {
            foreach (var note in _store.Load())
                _notes.Add(note);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = $"Nie udało się wczytać notatek: {ex.Message}";
        }
    }
}
