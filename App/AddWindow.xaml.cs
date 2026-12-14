using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WordTrainer;

public partial class AddWindow : Window
{
    private readonly List<Word> words;
    public Word? Result { get; private set; }
    public AddWindow(List<Word> words, string category)
    {
        InitializeComponent();
        this.words = words;
        Group.ItemsSource = words.Select(w => w.Category).Distinct().ToList();
        Group.SelectedItem = category;
    }
    private void Confirm(object sender, RoutedEventArgs e)
    {
        var entry = new Word(English.Text.Trim(), Russian.Text.Trim(), (string)Group.SelectedItem);
        var error = WordValidator.Error(entry, words);
        if (error != null)
        {
            ErrorText.Text = error;
            return;
        }
        Result = entry;
        DialogResult = true;
    }
}
