using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class ChoiceBuilder
{
    public static List<string> Build(Word target, IEnumerable<Word> words, TranslationDirection direction)
    {
        var comparer = StringComparer.OrdinalIgnoreCase;
        // Другой перевод того же исходного слова нельзя показывать как ошибочный.
        var valid = words.Where(w => comparer.Equals(direction.Prompt(w), direction.Prompt(target)))
            .Select(direction.Answer).ToHashSet(comparer);
        var distractors = words.OrderBy(w => w.Category == target.Category ? 0 : 1)
            .ThenBy(w => Random.Shared.Next()).Select(direction.Answer)
            .Where(answer => !valid.Contains(answer)).Distinct(comparer).Take(3);
        return distractors.Append(direction.Answer(target)).OrderBy(_ => Random.Shared.Next()).ToList();
    }
}
