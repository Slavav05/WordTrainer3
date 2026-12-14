using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class StudyHistory
{
    public static List<SessionResult> Sessions(IEnumerable<AttemptEntry> attempts) =>
        attempts.GroupBy(a => a.Session).Select(g => new SessionResult(g))
            .OrderByDescending(s => s.Started).ToList();
}
