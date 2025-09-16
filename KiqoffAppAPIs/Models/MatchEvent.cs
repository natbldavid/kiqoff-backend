using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class MatchEvent
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public int TypeId { get; set; }

    public int PlayerId { get; set; }

    public int? RelatedPlayerId { get; set; }

    public int TeamId { get; set; }

    public virtual Match Match { get; set; } = null!;

    public virtual User Player { get; set; } = null!;

    public virtual User? RelatedPlayer { get; set; }

    public virtual Team Team { get; set; } = null!;

    public virtual MatchEventType Type { get; set; } = null!;
}
