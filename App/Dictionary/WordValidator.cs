using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class WordValidator
{
    public static string? Error(Word word, IEnumerable<Word> existing)
    {
        if (string.IsNullOrWhiteSpace(word.English) || string.IsNullOrWhiteSpace(word.Russian))
            return "Введите слово и его перевод.";
        return existing.Any(w => w.Category == word.Category &&
            string.Equals(w.English, word.English, StringComparison.OrdinalIgnoreCase))
            ? "Такое слово уже есть в этой категории." : null;
    }
}
