using System;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly NoteStore _store = new();
    private readonly ObservableCollection<Note> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        NotesList.ItemsSource = _notes;

        try
        {
            foreach (var note in _store.Load())
                _notes.Add(note);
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
        if (content.Trim().Length == 0)
        {
            StatusText.Text = "Wpisz treść notatki.";
            ContentBox.Focus();
            return;
        }

        try
        {
            var note = _store.Add(title, content);
            _notes.Insert(0, note);
            TitleBox.Text = "";
            ContentBox.Text = "";
            StatusText.Text = $"Zapisano do {_store.FilePath}";
            TitleBox.Focus();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Błąd zapisu: {ex.Message}";
        }
    }
}
