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

        string raw = File.ReadAllText(_filePath, Encoding.UTF8).Replace("\r\n", "\n").Trim();
        if (string.IsNullOrEmpty(raw))
        {
            return;
        }

        string[] parts = raw.Split("\n\n## ", StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            string entry = i == 0 ? parts[i].Trim() : "## " + parts[i].Trim();
            _entries.Add(entry);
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

        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string entry = $"## {timestamp} — {title}\n{body}";
        _entries.Insert(0, entry);

        string content = string.Join("\n\n", _entries) + "\n";
        File.WriteAllText(_filePath, content, new UTF8Encoding(false));
        NotesList.ItemsSource = _entries.ToArray();
        TitleBox.Text = "";
        BodyBox.Text = "";
    }
}
