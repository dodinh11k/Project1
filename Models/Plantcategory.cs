using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Plantcategory
{
    public int Categoryid { get; set; }

    public string Categoryname { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plant> Plants { get; set; } = new List<Plant>();
}
