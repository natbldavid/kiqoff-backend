using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class Team
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? BadgeUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<MatchEvent> MatchEvents { get; set; } = new List<MatchEvent>();

    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();

    public virtual ICollection<PlayerStat> PlayerStats { get; set; } = new List<PlayerStat>();

    public virtual ICollection<TeamMembership> TeamMemberships { get; set; } = new List<TeamMembership>();

    public virtual ICollection<TeamRole> TeamRoles { get; set; } = new List<TeamRole>();

    public virtual ICollection<TeamStat> TeamStats { get; set; } = new List<TeamStat>();

    public virtual ICollection<Venue> Venues { get; set; } = new List<Venue>();
}
