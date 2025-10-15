using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Guide
{
    public int Guideid { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public int? Authorid { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual User? Author { get; set; }
}
