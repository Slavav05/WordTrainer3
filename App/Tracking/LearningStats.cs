using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class LearningStats
{
    public double Accuracy { get; }
    public int Today { get; }
    public int Streak { get; }
    public LearningStats(Progress data, DateTime date)
    {
        long total = (long)data.Correct + data.Incorrect;
        Accuracy = total == 0 ? 0 : 100.0 * data.Correct / total;
        var days = DaySummary.From(data.History);
        Today = DailyGoal.Today(days, date);
        Streak = StudyStreak.Count(days, date);
    }
}
