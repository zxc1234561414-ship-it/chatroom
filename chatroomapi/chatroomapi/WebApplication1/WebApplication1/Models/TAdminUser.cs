using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TAdminUser
{
    public int FId { get; set; }

    public string? FUsername { get; set; }

    public string? FEmail { get; set; }

    public string? FPassword { get; set; }

    public int? FRole { get; set; }

    public string? FPhone { get; set; }

    public bool? FIsDeleted { get; set; }

    public string? FCreatedAt { get; set; }

    public string? FLastLoginAt { get; set; }

    public int? FFailedLoginCount { get; set; }
}
