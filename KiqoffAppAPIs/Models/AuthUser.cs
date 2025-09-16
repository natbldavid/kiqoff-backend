using System;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Models;

public partial class AuthUser
{
    public int UserId { get; set; }

    public string PasswordHash { get; set; } = null!;

    public DateTime? LastLoginAt { get; set; }

    public virtual User User { get; set; } = null!;
}
