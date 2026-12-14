using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public sealed class SessionLedger
{
    private readonly Guid id = Guid.NewGuid();
    public const int Limit = 10;
    public int AnswerCount { get; private set; }
    public int CorrectCount { get; private set; }
    public bool Finished => AnswerCount >= Limit;

    public void Confirm(AttemptEntry entry)
    {
        if (Finished || entry.Session != id)
            throw new InvalidOperationException("Ответ не относится к активному испытанию.");
        AnswerCount++;
        if (entry.Correct) CorrectCount++;
    }

    public AttemptEntry Record(Question question, string answer) => new()
    {
        Session = id, Time = DateTimeOffset.Now, Prompt = question.Text,
        Expected = question.Expected, Chosen = answer, Direction = question.Direction.Label
    };
}
