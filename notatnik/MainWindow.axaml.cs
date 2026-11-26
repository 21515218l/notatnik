using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly List<string> _entries = new();
    private readonly string _filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "notatki.md"));

    public MainWindow()
    {
        InitializeComponent();
        LoadNotes();
    }

    private void LoadNotes()
    {
        _entries.Clear();
        if (!File.Exists(_filePath))
        {
            return;
        }

        string[] lines = File.ReadAllLines(_filePath, Encoding.UTF8);
        var current = new List<string>();
        foreach (string line in lines)
        {
            if (line.StartsWith("## ") && current.Count > 0)
            {
                _entries.Add(string.Join("\n", current).TrimEnd());
                current.Clear();
            }

            if (current.Count > 0 || !string.IsNullOrWhiteSpace(line))
            {
                current.Add(line);
            }
        }

        if (current.Count > 0)
        {
            _entries.Add(string.Join("\n", current).TrimEnd());
        }

        NotesList.ItemsSource = _entries.ToArray();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim() ?? "";
        string body = (BodyBox.Text ?? "").Replace("\r\n", "\n").Trim();
        if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(body))
        {
            return;
        }

        if (string.IsNullOrEmpty(title))
        {
            title = "Bez tytułu";
        }

        LoadNotes();
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string entry = string.IsNullOrEmpty(body)
            ? $"## {timestamp} — {title}"
            : $"## {timestamp} — {title}\n{body}";

        _entries.Insert(0, entry);

        string path = _filePath;
        string content = string.Join("\n\n", _entries) + "\n";

        try
        {
            File.WriteAllText(path, content, new UTF8Encoding(false));
            StatusText.Text = "Zapisano";
            NotesList.ItemsSource = _entries.ToArray();
            TitleBox.Text = "";
            BodyBox.Text = "";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
        }
    }
}
