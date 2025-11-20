using System;
using System.Collections.Generic;

namespace IntraDeskApp.Models;

public partial class TChatroom
{
    public int FId { get; set; }

    public int? FChatroomId { get; set; }

    public string? FChatroomName { get; set; }

    public int? FUserId { get; set; }

    public string? FUserName { get; set; }
}
