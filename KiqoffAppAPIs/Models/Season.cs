using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class Season
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();

    public virtual ICollection<PlayerStat> PlayerStats { get; set; } = new List<PlayerStat>();

    public virtual ICollection<TeamStat> TeamStats { get; set; } = new List<TeamStat>();
}
