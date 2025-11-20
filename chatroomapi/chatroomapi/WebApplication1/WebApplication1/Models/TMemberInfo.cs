using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TMemberInfo
{
    public int FMemberId { get; set; }

    public int FMemberLevelId { get; set; }

    public string FMemberName { get; set; } = null!;

    public string FPhoneNumber { get; set; } = null!;

    public string FGender { get; set; } = null!;

    public DateOnly FBirthday { get; set; }

    public string FPassword { get; set; } = null!;

    public string FEmail { get; set; } = null!;

    public DateTime FRegisterDate { get; set; }

    public DateTime FDueDate { get; set; }

    public int FPoints { get; set; }

    public bool FDelete { get; set; }

    public string? FAffiliateCode { get; set; }

    public bool FisBanned { get; set; }
}
