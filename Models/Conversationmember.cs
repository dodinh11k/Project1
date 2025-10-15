using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Conversationmember
{
    public int Id { get; set; }

    public int? Conversationid { get; set; }

    public int? Userid { get; set; }

    public virtual Conversation? Conversation { get; set; }

    public virtual User? User { get; set; }
}
