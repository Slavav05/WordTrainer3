using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WordTrainer;

public partial class MainWindow : Window
{
    private readonly IProgressStore store;
    private readonly PracticeDeck deck = new();
    private SessionLedger session = new();
    private Progress data;
    private Question? current;

    public MainWindow(IProgressStore store)
    {
        this.store = store;
        data = store.Load();
        InitializeComponent();
        Directions.ItemsSource = new TranslationDirection[] { new EnglishToRussian(), new RussianToEnglish() };
        Directions.SelectedIndex = 0;
        Categories.ItemsSource = data.Words.Select(w => w.Category).Distinct().ToList();
        Categories.SelectedIndex = 0;
        UpdateStatistics();
    }

    private List<Word> Available() => data.Words.Where(w => w.Category == (string?)Categories.SelectedItem &&
        (Review.IsChecked != true || data.Mistakes.Contains(w))).ToList();

    private void RefreshWords(Word? selected = null)
    {
        if (Categories.SelectedItem == null) return;
        var available = Available();
        deck.Reset();
        Words.ItemsSource = available;
        if (available.Count > 0) Words.SelectedItem = selected != null && available.Contains(selected) ? selected : available[0];
        else
        {
            current = null;
            Prompt.Text = "Ошибок нет";
            Answers.Children.Clear();
            Feedback.Text = "Выберите другую категорию или вернитесь к обычной тренировке.";
            Next.IsEnabled = false;
        }
    }

    private void CategoryChanged(object sender, SelectionChangedEventArgs e) => RefreshWords();
    private void ModeChanged(object sender, RoutedEventArgs e) => RefreshWords();
    private void DirectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Words.DisplayMemberPath = Directions.SelectedItem is RussianToEnglish ? "Russian" : "English";
        RefreshWords(Words.SelectedItem as Word);
    }
    private void WordChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Words.SelectedItem is Word word) ShowQuestion(word);
    }

    private void ShowQuestion(Word word)
    {
        current = new Question(word, data.Words, (TranslationDirection)Directions.SelectedItem);
        deck.Visit(word);
        Prompt.Text = current.Text;
        Feedback.Text = "";
        Answers.Children.Clear();
        Answers.IsEnabled = true;
        Next.IsEnabled = false;
        foreach (var option in current.Options)
        {
            var button = new Button { Content = new TextBlock { Text = option, TextWrapping = TextWrapping.Wrap },
                Tag = option, Margin = new Thickness(3), MinHeight = 46 };
            button.Click += AnswerClick;
            Answers.Children.Add(button);
        }
    }

    private void AnswerClick(object sender, RoutedEventArgs e)
    {
        if (session.Finished || current == null || current.Answered) return;
        string answer = (string)((Button)sender).Tag;
        var entry = session.Record(current, answer);
        var updated = data with {
            Correct = data.Correct + (entry.Correct ? 1 : 0),
            Incorrect = data.Incorrect + (entry.Correct ? 0 : 1),
            History = new(data.History) { entry },
            Mistakes = MistakeList.AfterAnswer(data.Mistakes, current.Target, entry.Correct)
        };
        if (!TrySave(updated)) return;
        current.Check(answer);
        session.Confirm(entry);
        data = updated;
        Answers.IsEnabled = false;
        Next.IsEnabled = true;
        Feedback.Text = entry.Correct ? "Верно!" : $"Правильный перевод — {current.Expected}.";
        if (Review.IsChecked == true && entry.Correct)
        {
            // Оставляем обратную связь на экране, но убираем выученное слово из списка.
            Words.ItemsSource = Available();
        }
        if (session.Finished)
        {
            SetRoundControls(false);
            Prompt.Text = "Испытание завершено";
            Feedback.Text += $"\nПравильных ответов за раунд: {session.CorrectCount} из {SessionLedger.Limit}.";
            Retry.Focus();
        }
        UpdateStatistics();
    }

    private void SetRoundControls(bool active)
    {
        Selectors.IsEnabled = Review.IsEnabled = DictionaryButton.IsEnabled = AddButton.IsEnabled = active;
        Instruction.Visibility = Answers.Visibility = Next.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
        Retry.Visibility = active ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Restart(object sender, RoutedEventArgs e)
    {
        if (!session.Finished) return;
        session = new SessionLedger();
        SetRoundControls(true);
        if (Review.IsChecked == true && Available().Count == 0) Review.IsChecked = false;
        RefreshWords();
        UpdateStatistics();
    }

    private void UpdateStatistics()
    {
        var stats = new LearningStats(data, DateTime.Today);
        Statistics.Text = $"Верно: {data.Correct}\nОшибок: {data.Incorrect}\nТочность: {stats.Accuracy:0}%";
        GoalText.Text = $"{session.AnswerCount} / {SessionLedger.Limit}";
        GoalBar.Maximum = SessionLedger.Limit;
        GoalBar.Value = session.AnswerCount;
        DailyText.Text = $"Цель на сегодня: {Math.Min(stats.Today, DailyGoal.Target)} / {DailyGoal.Target}";
        StreakText.Text = $"Дней подряд: {stats.Streak}";
        MistakeCount.Text = $"Слов на повторение: {data.Mistakes.Count}";
    }

    private void NextWord(object sender, RoutedEventArgs e)
    {
        var pool = Available();
        if (pool.Count == 0) { RefreshWords(); return; }
        var next = deck.Next(pool, current?.Target);
        if (Equals(Words.SelectedItem, next)) ShowQuestion(next);
        else Words.SelectedItem = next;
    }

    private void OpenDictionary(object sender, RoutedEventArgs e)
    {
        var dialog = new DictionaryWindow(data.Words) { Owner = this };
        if (dialog.ShowDialog() == true && dialog.Selection is Word word) SelectForPractice(word);
    }

    private void OpenHistory(object sender, RoutedEventArgs e) =>
        new HistoryWindow(data.History) { Owner = this }.ShowDialog();

    private void SelectForPractice(Word word)
    {
        Review.IsChecked = false;
        Categories.SelectedItem = word.Category;
        RefreshWords(word);
    }

    private void AddWord(object sender, RoutedEventArgs e)
    {
        var dialog = new AddWindow(data.Words, (string)Categories.SelectedItem) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Result is not Word added) return;
        var updated = data with { Words = new(data.Words) { added } };
        if (!TrySave(updated)) return;
        data = updated;
        SelectForPractice(added);
    }

    private bool TrySave(Progress updated)
    {
        try { store.Save(updated); return true; }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Не удалось записать данные на диск. " + ex.Message,
                "Сохранение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }
}
