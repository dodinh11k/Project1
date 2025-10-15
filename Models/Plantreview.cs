using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Plantreview
{
    public int Reviewid { get; set; }

    public int? Plantid { get; set; }

    public int? Userid { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Plant? Plant { get; set; }

    public virtual User? User { get; set; }
}
