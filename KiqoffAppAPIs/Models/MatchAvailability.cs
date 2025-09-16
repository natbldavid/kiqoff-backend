using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class MatchAvailability
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public int UserId { get; set; }

    public string RsvpStatus { get; set; } = null!;

    public DateTime? RespondedAt { get; set; }

    public string SelectionStatus { get; set; } = null!;

    public int? SelectedBy { get; set; }

    public DateTime? SelectedAt { get; set; }

    public virtual Match Match { get; set; } = null!;

    public virtual User? SelectedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
