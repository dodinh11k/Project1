using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Plant
{
    public int Plantid { get; set; }

    public string Name { get; set; } = null!;

    public string? Scientificname { get; set; }

    public string? Origin { get; set; }

    public string? Status { get; set; }

    public string? Imageurl { get; set; }

    public int? Categoryid { get; set; }

    public int? Regionid { get; set; }

    public decimal? Avgrating { get; set; }

    public int? Ratingcount { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Plantcategory? Category { get; set; }

    public virtual ICollection<Plantdetail> Plantdetails { get; set; } = new List<Plantdetail>();

    public virtual ICollection<Plantreview> Plantreviews { get; set; } = new List<Plantreview>();

    public virtual Region? Region { get; set; }
}
