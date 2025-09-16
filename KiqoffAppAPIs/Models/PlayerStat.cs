using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class PlayerStat
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int TeamId { get; set; }

    public int SeasonId { get; set; }

    public int? CompetitionId { get; set; }

    public int Appearances { get; set; }

    public int Starts { get; set; }

    public int Goals { get; set; }

    public int Assists { get; set; }

    public int YellowCards { get; set; }

    public int RedCards { get; set; }

    public int CleanSheets { get; set; }

    public DateTime LastCalculatedAt { get; set; }

    public virtual Competition? Competition { get; set; }

    public virtual Season Season { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
