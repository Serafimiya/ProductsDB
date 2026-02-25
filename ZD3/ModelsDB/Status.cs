using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Status
{
    public int Idstatus { get; set; }

    public string? Status1 { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
