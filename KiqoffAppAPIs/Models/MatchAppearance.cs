using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class MatchAppearance
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public int UserId { get; set; }

    public bool Started { get; set; }

    public int PositionId { get; set; }

    public virtual Match Match { get; set; } = null!;

    public virtual Position Position { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
