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
        if (File.Exists(_filePath))
        {
            string raw = File.ReadAllText(_filePath, Encoding.UTF8);
            var blocks = raw.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
            _entries.Clear();
            foreach (var block in blocks)
            {
                _entries.Add(block.Trim());
            }
            NotesList.ItemsSource = _entries.ToArray();
        }
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim() ?? "";
        string body = BodyBox.Text?.Trim() ?? "";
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
