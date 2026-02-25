using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Type
{
    public int Idtype { get; set; }

    public string? NameType { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
