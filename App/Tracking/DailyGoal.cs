using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class DailyGoal
{
    public const int Target = 10;
    public static int Today(IEnumerable<DaySummary> days, DateTime today) =>
        days.FirstOrDefault(d => d.Day == today.Date)?.Answers ?? 0;
}
