using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class PracticeDeck
{
    private readonly HashSet<Word> seen = new();
    public void Reset() => seen.Clear();
    public void Visit(Word word) => seen.Add(word);
    public Word Next(IReadOnlyList<Word> pool, Word? previous)
    {
        var remaining = pool.Where(w => !seen.Contains(w)).ToList();
        if (remaining.Count == 0)
        {
            Reset();
            remaining = pool.Where(w => pool.Count == 1 || w != previous).ToList();
        }
        return remaining[Random.Shared.Next(remaining.Count)];
    }
}
