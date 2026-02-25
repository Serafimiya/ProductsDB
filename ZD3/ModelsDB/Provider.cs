using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Provider
{
    public int Idprovider { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
