using System;
using System.Collections.Generic;

namespace IntraDeskApp.Models;

public partial class TAffiliate
{
    public string? FAffiliateCode { get; set; }

    public string? FReferralUrl { get; set; }

    public int? FClicks { get; set; }
}
