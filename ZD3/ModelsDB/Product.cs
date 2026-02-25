using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Product
{
    public int Idproduct { get; set; }

    public string? Article { get; set; }

    public int? Idname { get; set; }

    public int? Price { get; set; }

    public int? MaxDiscount { get; set; }

    public int? Idmanufacturer { get; set; }

    public int? Idprovider { get; set; }

    public int? Idtype { get; set; }

    public int? Discount { get; set; }

    public int? Count { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public virtual Manufacturer? IdmanufacturerNavigation { get; set; }

    public virtual Name? IdnameNavigation { get; set; }

    public virtual Provider? IdproviderNavigation { get; set; }

    public virtual Type? IdtypeNavigation { get; set; }
}
