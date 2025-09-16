using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? DisplayPhotoUrl { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual AuthUser? AuthUser { get; set; }

    public virtual ICollection<MatchAppearance> MatchAppearances { get; set; } = new List<MatchAppearance>();

    public virtual ICollection<MatchAvailability> MatchAvailabilitySelectedByNavigations { get; set; } = new List<MatchAvailability>();

    public virtual ICollection<MatchAvailability> MatchAvailabilityUsers { get; set; } = new List<MatchAvailability>();

    public virtual ICollection<Match> MatchCreatedByNavigations { get; set; } = new List<Match>();

    public virtual ICollection<MatchEvent> MatchEventPlayers { get; set; } = new List<MatchEvent>();

    public virtual ICollection<MatchEvent> MatchEventRelatedPlayers { get; set; } = new List<MatchEvent>();

    public virtual ICollection<Match> MatchUpdatedByNavigations { get; set; } = new List<Match>();

    public virtual ICollection<PlayerStat> PlayerStats { get; set; } = new List<PlayerStat>();

    public virtual ICollection<TeamMembership> TeamMemberships { get; set; } = new List<TeamMembership>();

    public virtual ICollection<TeamRole> TeamRoleGrantedByNavigations { get; set; } = new List<TeamRole>();

    public virtual ICollection<TeamRole> TeamRoleUsers { get; set; } = new List<TeamRole>();
}
