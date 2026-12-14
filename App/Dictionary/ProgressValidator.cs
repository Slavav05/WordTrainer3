using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer;

public static class ProgressValidator
{
    public static bool Valid(Progress? data) =>
        data?.Words is { Count: > 0 } && data.Correct >= 0 && data.Incorrect >= 0 &&
        data.Version is >= 1 and <= 2 && data.Words.All(w => w != null &&
            !string.IsNullOrWhiteSpace(w.English) && !string.IsNullOrWhiteSpace(w.Russian) &&
            !string.IsNullOrWhiteSpace(w.Category)) && data.Mistakes != null &&
        data.Mistakes.All(w => data.Words.Contains(w)) && data.History != null &&
        data.History.All(a => a != null && a.Session != Guid.Empty && !string.IsNullOrEmpty(a.Expected));
}
