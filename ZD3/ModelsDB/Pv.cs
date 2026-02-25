using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Pv
{
    public int Idpv { get; set; }

    public string? Adress { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
