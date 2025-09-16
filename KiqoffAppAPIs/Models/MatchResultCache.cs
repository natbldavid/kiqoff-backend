using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class MatchResultCache
{
    public int MatchId { get; set; }

    public int HomeGoals { get; set; }

    public int AwayGoals { get; set; }

    public string Result { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public virtual Match Match { get; set; } = null!;
}
