using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Name
{
    public int Idname { get; set; }

    public string? Name1 { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
