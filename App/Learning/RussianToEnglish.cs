using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class RussianToEnglish : TranslationDirection
{
    public override string Prompt(Word word) => word.Russian;
    public override string Answer(Word word) => word.English;
    public override string Label => "Русский → английский";
}
