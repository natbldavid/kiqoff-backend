using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class Competition
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();

    public virtual ICollection<PlayerStat> PlayerStats { get; set; } = new List<PlayerStat>();
}
