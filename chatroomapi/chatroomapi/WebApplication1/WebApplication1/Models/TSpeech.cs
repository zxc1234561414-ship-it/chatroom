using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TSpeech
{
    public int FId { get; set; }

    public int? FUserId { get; set; }

    public string? FDate { get; set; }

    public DateTime? FAlterDate { get; set; }

    public string? FUserName { get; set; }

    public string? FSpeech { get; set; }

    public bool? FState { get; set; }

    public int? FChatroomId { get; set; }
}
