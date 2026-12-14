using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class DaySummary
{
    public DateTime Day { get; }
    public int Answers { get; }
    private DaySummary(DateTime day, int answers) { Day = day; Answers = answers; }
    public static List<DaySummary> From(IEnumerable<AttemptEntry> entries) =>
        entries.GroupBy(a => a.Time.Date).Select(g => new DaySummary(g.Key, g.Count())).ToList();
}
