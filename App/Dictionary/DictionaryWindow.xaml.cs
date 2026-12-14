using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WordTrainer;

public partial class DictionaryWindow : Window
{
    private readonly List<Word> words;
    public Word? Selection => List.SelectedItem as Word;
    public DictionaryWindow(List<Word> words)
    {
        this.words = words;
        InitializeComponent();
        Filter();
    }

    private void Filter()
    {
        var matches = WordSearch.Find(words, Query.Text);
        List.ItemsSource = matches;
        CountLabel.Text = $"Найдено: {matches.Count}";
        PracticeButton.IsEnabled = Selection != null;
    }
    private void Search(object sender, TextChangedEventArgs e) => Filter();
    private void SelectionChange(object sender, SelectionChangedEventArgs e) => PracticeButton.IsEnabled = Selection != null;
    private void Practice(object sender, RoutedEventArgs e) { if (Selection != null) DialogResult = true; }
}
