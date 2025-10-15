using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Conversation
{
    public int Conversationid { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Conversationmember> Conversationmembers { get; set; } = new List<Conversationmember>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
