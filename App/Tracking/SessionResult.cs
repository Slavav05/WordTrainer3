using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class SessionResult
{
    public DateTimeOffset Started { get; }
    public int Count { get; }
    public int Correct { get; }
    public string Summary => $"{Started:dd.MM.yyyy HH:mm}    ·    {Correct} из {Count} верно";
    public SessionResult(IEnumerable<AttemptEntry> attempts)
    {
        Started = attempts.Min(a => a.Time);
        Count = attempts.Count();
        Correct = attempts.Count(a => a.Correct);
    }
}
