using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class MistakeList
{
    public static List<Word> AfterAnswer(IEnumerable<Word> previous, Word word, bool correct)
    {
        var result = previous.Where(w => w != word).ToList();
        if (!correct) result.Add(word);
        return result;
    }
}
