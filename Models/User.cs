using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class User
{
    public int Userid { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Fullname { get; set; }

    public string? Email { get; set; }

    public string? Role { get; set; }

    public DateTime? Createdat { get; set; }

    public string? Avatar { get; set; }

    public virtual ICollection<Conversationmember> Conversationmembers { get; set; } = new List<Conversationmember>();

    public virtual ICollection<Guide> Guides { get; set; } = new List<Guide>();

    public virtual ICollection<Message> MessageReceivers { get; set; } = new List<Message>();

    public virtual ICollection<Message> MessageSenders { get; set; } = new List<Message>();

    public virtual ICollection<Plantreview> Plantreviews { get; set; } = new List<Plantreview>();
}
