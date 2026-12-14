using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class ProgressUpgrade
{
    public static Progress Apply(Progress data)
    {
        if (data.Version >= 2) return data;
        var words = new List<Word>(data.Words);
        foreach (var word in Vocabulary.Initial().Words)
            if (WordValidator.Error(word, words) == null) words.Add(word);
        return data with { Version = 2, Words = words };
    }
}
