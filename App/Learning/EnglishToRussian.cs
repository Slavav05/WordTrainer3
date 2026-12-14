using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class EnglishToRussian : TranslationDirection
{
    public override string Prompt(Word word) => word.English;
    public override string Answer(Word word) => word.Russian;
    public override string Label => "Английский → русский";
}
