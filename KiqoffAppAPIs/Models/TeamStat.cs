using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class TeamStat
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public int SeasonId { get; set; }

    public int Played { get; set; }

    public int Wins { get; set; }

    public int Draws { get; set; }

    public int Losses { get; set; }

    public int GoalsFor { get; set; }

    public int GoalsAgainst { get; set; }

    public int CleanSheets { get; set; }

    public DateTime LastCalculatedAt { get; set; }

    public virtual Season Season { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;
}
