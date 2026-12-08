using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Notatnik;

public class NoteItem
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public override string ToString() => $"{CreatedAt:yyyy-MM-dd HH:mm} - {Title}";
}

public partial class MainWindow : Window
{
    private const string NotesFilePath = "notes.json";
    private List<NoteItem> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadNotes();
    }

    private void LoadNotes()
    {
        if (File.Exists(NotesFilePath))
        {
            var json = File.ReadAllText(NotesFilePath);
            _notes = JsonSerializer.Deserialize<List<NoteItem>>(json) ?? new();
        }
        RefreshList();
    }

    private void RefreshList()
    {
        NotesListBox.ItemsSource = null;
        NotesListBox.ItemsSource = _notes;
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleTextBox.Text?.Trim() ?? string.Empty;
        var content = ContentTextBox.Text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(content))
            return;

        _notes.Add(new NoteItem
        {
            Title = title,
            Content = content,
            CreatedAt = DateTime.Now
        });

        var json = JsonSerializer.Serialize(_notes, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(NotesFilePath, json);

        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        RefreshList();
    }

    private void NotesListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NotesListBox.SelectedItem is NoteItem note)
        {
            TitleTextBox.Text = note.Title;
            ContentTextBox.Text = note.Content;
        }
    }
}
