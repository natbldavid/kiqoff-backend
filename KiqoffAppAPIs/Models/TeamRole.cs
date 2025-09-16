using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class TeamRole
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public int UserId { get; set; }

    public int RoleId { get; set; }

    public int? GrantedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User GrantedByNavigation { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
