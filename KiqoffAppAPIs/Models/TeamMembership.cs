using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class TeamMembership
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public int UserId { get; set; }

    public int PrimaryPositionId { get; set; }

    public DateOnly JoinedAt { get; set; }

    public DateOnly? LeftAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Position PrimaryPosition { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
