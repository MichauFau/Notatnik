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

        var lines = File.ReadAllLines(NotesFilePath, Encoding.UTF8);
        NoteItem? current = null;
        var contentLines = new List<string>();

        foreach (var line in lines)
        {
            if (line.StartsWith("## "))
            {
                if (current != null)
                {
                    current.Content = string.Join(Environment.NewLine, contentLines).TrimEnd();
                    _notes.Add(current);
                }

                var header = line.Substring(3).Trim();
                var parts = header.Split(" — ", 2, StringSplitOptions.None);
                current = new NoteItem
                {
                    Header = header,
                    Title = parts.Length == 2 ? parts[1] : header
                };
                contentLines.Clear();
            }
            else if (current != null)
            {
                contentLines.Add(line);
            }
        }

        if (current != null)
        {
            current.Content = string.Join(Environment.NewLine, contentLines).TrimEnd();
            _notes.Add(current);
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

        try
        {
            var existing = File.Exists(NotesFilePath) ? File.ReadAllText(NotesFilePath, Encoding.UTF8).Trim() : string.Empty;
            var updated = string.IsNullOrEmpty(existing)
                ? newEntry + Environment.NewLine
                : newEntry + Environment.NewLine + Environment.NewLine + existing + Environment.NewLine;

            File.WriteAllText(NotesFilePath, updated, new UTF8Encoding(false));

            StatusTextBlock.Text = string.Empty;
            TitleTextBox.Text = string.Empty;
            ContentTextBox.Text = string.Empty;
            LoadNotes();
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = $"Nie udało się zapisać notatki: {ex.Message}";
        }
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
