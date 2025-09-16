using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class Match
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public string OpponentName { get; set; } = null!;

    public int SeasonId { get; set; }

    public int? CompetitionId { get; set; }

    public int? VenueId { get; set; }

    public DateTime KickoffAt { get; set; }

    public DateTime? MeetAt { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Competition? Competition { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<MatchAppearance> MatchAppearances { get; set; } = new List<MatchAppearance>();

    public virtual ICollection<MatchAvailability> MatchAvailabilities { get; set; } = new List<MatchAvailability>();

    public virtual ICollection<MatchEvent> MatchEvents { get; set; } = new List<MatchEvent>();

    public virtual MatchResultCache? MatchResultCache { get; set; }

    public virtual Season Season { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }

    public virtual Venue? Venue { get; set; }
}
