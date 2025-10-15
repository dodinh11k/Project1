using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Contact
{
    public int Contactid { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Message { get; set; }

    public DateTime? Submittedat { get; set; }
}
