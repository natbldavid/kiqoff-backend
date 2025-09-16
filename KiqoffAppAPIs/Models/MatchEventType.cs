using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class MatchEventType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<MatchEvent> MatchEvents { get; set; } = new List<MatchEvent>();
}
