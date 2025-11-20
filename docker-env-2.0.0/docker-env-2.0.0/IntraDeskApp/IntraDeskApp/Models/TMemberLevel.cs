using System;
using System.Collections.Generic;

namespace IntraDeskApp.Models;

public partial class TMemberLevel
{
    public int FMemberLevelId { get; set; }

    public string FLevelName { get; set; } = null!;

    public int FPointsShouldPayByMonth { get; set; }
}
