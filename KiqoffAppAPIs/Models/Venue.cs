using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class Venue
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Address { get; set; }

    public int? TeamId { get; set; }

    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();

    public virtual Team? Team { get; set; }
}
