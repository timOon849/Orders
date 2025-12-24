using System;
using System.Collections.Generic;

namespace Orders.Data;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Email { get; set; }

    public int? CustomerId { get; set; }

    public virtual Customer? Customer { get; set; }
}
