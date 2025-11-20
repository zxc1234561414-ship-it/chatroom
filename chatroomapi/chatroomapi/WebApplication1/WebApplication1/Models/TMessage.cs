using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TMessage
{
    public int FId { get; set; }

    public int? FUserId { get; set; }

    public string? FUserName { get; set; }

    public string? FContent { get; set; }

    public string? FDate { get; set; }

    public int? FChatroomId { get; set; }

    public bool? FState { get; set; }
}
