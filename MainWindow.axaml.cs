using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly NotesStore _store = NotesStore.CreateDefault();

    public MainWindow()
    {
        InitializeComponent();
        FilePathText.Text = $"Plik: {_store.FilePath}";
        ReloadNotes();
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim() ?? "";
        string content = ContentBox.Text ?? "";

        if (title.Length == 0 && content.Trim().Length == 0)
        {
            StatusText.Text = "Wpisz tytuł lub treść notatki.";
            return;
        }

        try
        {
            _store.Add(new Note(title, DateTime.Now, content));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = $"Nie udało się zapisać notatki: {ex.Message}";
            return;
        }

        TitleBox.Text = "";
        ContentBox.Text = "";
        StatusText.Text = "Notatka zapisana.";
        ReloadNotes();
        TitleBox.Focus();
    }

    private void ReloadButton_Click(object? sender, RoutedEventArgs e) => ReloadNotes();

    private void ReloadNotes()
    {
        try
        {
            NotesList.ItemsSource = _store.Load();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = $"Nie udało się wczytać notatek: {ex.Message}";
        }
    }
}
