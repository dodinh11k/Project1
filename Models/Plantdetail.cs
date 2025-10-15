using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Plantdetail
{
    public int Detailid { get; set; }

    public int? Plantid { get; set; }

    public string Title { get; set; } = null!;

    public string? Detailtext { get; set; }

    public string? Imageurl { get; set; }

    public string? Growthduration { get; set; }

    public string? Harvestseason { get; set; }

    public string? Soilrequirements { get; set; }

    public string? Climaterequirements { get; set; }

    public string? Identificationsigns { get; set; }

    public string? Commondiseases { get; set; }

    public string? Suitableclimate { get; set; }

    public string? Wateringneeds { get; set; }

    public string? Fertilizationguidelines { get; set; }

    public string? Usage { get; set; }

    public string? Caretips { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Plant? Plant { get; set; }
}
