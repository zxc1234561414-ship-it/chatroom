using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TBuyPoint
{
    public int? FBuyPointId { get; set; }

    public int? FMemberId { get; set; }

    public DateTime? FBuyPointTime { get; set; }

    public int? FPointPlanId { get; set; }

    public int? FBuyPointsCounts { get; set; }

    public decimal? FBuyPointPay { get; set; }

    public int? FGrantedPoints { get; set; }

    public string? FPaymentMethod { get; set; }

    public string? FBuyPointResult { get; set; }
}
