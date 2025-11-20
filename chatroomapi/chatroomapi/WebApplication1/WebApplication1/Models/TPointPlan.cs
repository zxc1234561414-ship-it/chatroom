using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TPointPlan
{
    public int FPointPlanId { get; set; }

    public string? FPlanName { get; set; }

    public int? FPointsGranted { get; set; }

    public int? FBonusPoints { get; set; }

    public decimal? FPriceNtd { get; set; }

    public int? FIsActive { get; set; }

    public DateTime? FCreatedAt { get; set; }

    public DateTime? FUpdatedAt { get; set; }
}
