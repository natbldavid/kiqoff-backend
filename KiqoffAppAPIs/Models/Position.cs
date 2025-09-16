using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class Position
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<MatchAppearance> MatchAppearances { get; set; } = new List<MatchAppearance>();

    public virtual ICollection<TeamMembership> TeamMemberships { get; set; } = new List<TeamMembership>();
}
