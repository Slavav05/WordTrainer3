using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class StudyStreak
{
    public static int Count(IEnumerable<DaySummary> days, DateTime today)
    {
        var active = days.Select(d => d.Day).ToHashSet();
        var cursor = active.Contains(today.Date) ? today.Date : today.Date.AddDays(-1);
        int length = 0;
        while (active.Contains(cursor)) { length++; cursor = cursor.AddDays(-1); }
        return length;
    }
}
