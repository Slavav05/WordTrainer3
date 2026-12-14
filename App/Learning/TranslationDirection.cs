using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public abstract class TranslationDirection
{
    public abstract string Prompt(Word word);
    public abstract string Answer(Word word);
    public abstract string Label { get; }
    public override string ToString() => Label;
}
