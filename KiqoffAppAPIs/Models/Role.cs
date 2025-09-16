using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class Role
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<TeamRole> TeamRoles { get; set; } = new List<TeamRole>();
}
