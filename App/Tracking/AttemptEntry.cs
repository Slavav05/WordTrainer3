using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class AttemptEntry
{
    public Guid Session { get; init; }
    public DateTimeOffset Time { get; init; }
    public string Prompt { get; init; } = "";
    public string Expected { get; init; } = "";
    public string Chosen { get; init; } = "";
    public string Direction { get; init; } = "";
    public bool Correct => Chosen == Expected;
}
