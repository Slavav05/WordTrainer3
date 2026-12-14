using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed record Word(string English, string Russian, string Category)
{
    public override string ToString() => English;
}

public sealed record Progress(List<Word> Words, int Correct = 0, int Incorrect = 0)
{
    public int Version { get; init; } = 1;
    public List<AttemptEntry> History { get; init; } = new();
    public List<Word> Mistakes { get; init; } = new();
}

public sealed class Question
{
    public Word Target { get; }
    public IReadOnlyList<string> Options { get; }
    public bool Answered { get; private set; }

    public TranslationDirection Direction { get; }
    public string Text => Direction.Prompt(Target);
    public string Expected => Direction.Answer(Target);

    public Question(Word target, IEnumerable<Word> dictionary, TranslationDirection direction)
    {
        Target = target;
        Direction = direction;
        Options = ChoiceBuilder.Build(target, dictionary, direction);
    }

    public bool Check(string answer)
    {
        if (Answered || !Options.Contains(answer))
            throw new InvalidOperationException("Этот ответ нельзя принять.");
        Answered = true;
        return answer == Expected;
    }
}

public static class Vocabulary
{
    public static Progress Initial() => new(new()
    {
        new("fox","лиса","Животные"), new("owl","сова","Животные"),
        new("bear","медведь","Животные"), new("hare","заяц","Животные"),
        new("pear","груша","Фрукты"), new("peach","персик","Фрукты"),
        new("plum","слива","Фрукты"), new("apple","яблоко","Фрукты"),
        new("read","читать","Глаголы"), new("swim","плавать","Глаголы"),
        new("draw","рисовать","Глаголы"), new("sleep","спать","Глаголы"),
        new("deer","олень","Животные"),
        new("otter","выдра","Животные"),
        new("lynx","рысь","Животные"),
        new("eagle","орёл","Животные"),
        new("cherry","вишня","Фрукты"),
        new("grape","виноград","Фрукты"),
        new("melon","дыня","Фрукты"),
        new("lemon","лимон","Фрукты"),
        new("walk","идти","Глаголы"),
        new("listen","слушать","Глаголы"),
        new("write","писать","Глаголы"),
        new("paint","раскрашивать","Глаголы"),
        new("street","улица","Город"),
        new("square","площадь","Город"),
        new("bridge","мост","Город"),
        new("station","станция","Город"),
        new("library","библиотека","Город"),
        new("market","рынок","Город"),
        new("museum","музей","Город"),
        new("park","парк","Город"),
        new("table","стол","Дом"),
        new("shelf","полка","Дом"),
        new("lamp","лампа","Дом"),
        new("door","дверь","Дом"),
        new("blanket","одеяло","Дом"),
        new("mirror","зеркало","Дом"),
        new("kettle","чайник","Дом"),
        new("pillow","подушка","Дом"),
        new("river","река","Природа"),
        new("forest","лес","Природа"),
        new("cloud","облако","Природа"),
        new("lake","озеро","Природа"),
        new("mountain","гора","Природа"),
        new("island","остров","Природа"),
        new("wind","ветер","Природа"),
        new("meadow","луг","Природа")
    }) { Version = 2 };
}
