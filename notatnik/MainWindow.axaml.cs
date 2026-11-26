using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly List<string> _notes = new();
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "notes.json");

    public MainWindow()
    {
        InitializeComponent();
        LoadNotes();
    }

    private void LoadNotes()
    {
        if (File.Exists(_filePath))
        {
            var loaded = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(_filePath));
            if (loaded != null)
            {
                _notes.AddRange(loaded);
                NotesList.ItemsSource = _notes.ToArray();
            }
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

        _notes.Add($"{title}: {body}");
        File.WriteAllText(_filePath, JsonSerializer.Serialize(_notes));
        NotesList.ItemsSource = _notes.ToArray();
        TitleBox.Text = "";
        BodyBox.Text = "";
    }
}
