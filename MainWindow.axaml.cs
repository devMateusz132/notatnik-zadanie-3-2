using System;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly NotesStore _store = NotesStore.ForProjectFolder();
    private readonly ObservableCollection<Note> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        NotesList.ItemsSource = _notes;
        ReloadNotes();
    }

    private void ReloadNotes()
    {
        _notes.Clear();
        try
        {
            foreach (var note in _store.Load())
                _notes.Add(note);
            StatusText.Text = $"Plik: {_store.FilePath}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się wczytać notatek: {ex.Message}";
        }
    }

    private void SaveButton_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            _store.Add(TitleBox.Text ?? "", BodyBox.Text ?? "", DateTime.Now);
        }
        catch (ArgumentException ex)
        {
            StatusText.Text = ex.Message;
            return;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać notatki: {ex.Message}";
            return;
        }

        TitleBox.Text = "";
        BodyBox.Text = "";
        ReloadNotes();
        StatusText.Text = $"Zapisano w {_store.FilePath}";
        TitleBox.Focus();
    }
}
