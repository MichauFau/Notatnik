using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Notatnik;

public class NoteItem
{
    public string Header { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public override string ToString() => Header;
}

public partial class MainWindow : Window
{
    private const string NotesFilePath = "notatki.md";
    private List<NoteItem> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadNotes();
    }

    private void LoadNotes()
    {
        _notes.Clear();
        if (!File.Exists(NotesFilePath))
        {
            RefreshList();
            return;
        }

        var text = File.ReadAllText(NotesFilePath, Encoding.UTF8);
        var blocks = text.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var block in blocks)
        {
            var lines = block.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            if (lines.Length == 0) continue;

            var header = lines[0].TrimStart('#', ' ');
            var parts = header.Split(" — ", 2, StringSplitOptions.None);
            var title = parts.Length == 2 ? parts[1] : header;
            var content = lines.Length > 1 ? string.Join(Environment.NewLine, lines, 1, lines.Length - 1) : string.Empty;

            _notes.Add(new NoteItem
            {
                Header = header,
                Title = title,
                Content = content
            });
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
        var content = ContentTextBox.Text?.TrimEnd() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(content))
            return;

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        var header = $"{timestamp} — {title}";
        var newEntry = $"## {header}{Environment.NewLine}{content}";

        var existing = File.Exists(NotesFilePath) ? File.ReadAllText(NotesFilePath, Encoding.UTF8).Trim() : string.Empty;
        var updated = string.IsNullOrEmpty(existing)
            ? newEntry + Environment.NewLine
            : newEntry + Environment.NewLine + Environment.NewLine + existing + Environment.NewLine;

        File.WriteAllText(NotesFilePath, updated, new UTF8Encoding(false));

        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        LoadNotes();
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
