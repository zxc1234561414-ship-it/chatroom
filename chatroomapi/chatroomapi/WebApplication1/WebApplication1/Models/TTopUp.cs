using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TTopUp
{
    public int FTopUpId { get; set; }

    public int? FMemberId { get; set; }

    public DateTime? FTopUpTime { get; set; }

    public int? FProductId { get; set; }

    public int? FTopUpCounts { get; set; }

    public int? FTopUpPoints { get; set; }

    public string? FTopUpResult { get; set; }
}
