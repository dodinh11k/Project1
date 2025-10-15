using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Message
{
    public int Messageid { get; set; }

    public int? Conversationid { get; set; }

    public int? Senderid { get; set; }

    public int? Receiverid { get; set; }

    public string Content { get; set; } = null!;

    public bool? Isread { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Conversation? Conversation { get; set; }

    public virtual User? Receiver { get; set; }

    public virtual User? Sender { get; set; }
}
