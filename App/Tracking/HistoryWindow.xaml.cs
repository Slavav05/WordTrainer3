using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WordTrainer;

public partial class HistoryWindow : Window
{
    public HistoryWindow(List<AttemptEntry> attempts)
    {
        InitializeComponent();
        Entries.ItemsSource = attempts.AsEnumerable().Reverse().ToList();
        var sessions = StudyHistory.Sessions(attempts);
        Sessions.ItemsSource = sessions;
        Summary.Text = attempts.Count == 0 ? "Ответьте на первое слово, чтобы увидеть его здесь."
            : $"Занятий: {sessions.Count}    Ответов: {attempts.Count}";
    }
}
