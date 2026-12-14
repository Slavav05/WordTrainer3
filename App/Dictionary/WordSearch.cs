using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class WordSearch
{
    public static List<Word> Find(IEnumerable<Word> words, string query)
    {
        string term = query.Trim();
        return words.Where(w => w.English.Contains(term, StringComparison.OrdinalIgnoreCase)
            || w.Russian.Contains(term, StringComparison.OrdinalIgnoreCase)
            || w.Category.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(w => w.Category).ThenBy(w => w.English).ToList();
    }
}
