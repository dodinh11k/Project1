using System;

namespace WebApplication2.Models;

public partial class Reviewlike
{
    public int Id { get; set; }

    public int Reviewid { get; set; }

    public int Userid { get; set; }

    public DateTime Createdat { get; set; }
}


