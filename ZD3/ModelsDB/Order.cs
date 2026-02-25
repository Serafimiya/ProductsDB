using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Order
{
    public int Idorder { get; set; }

    public string? Article { get; set; }

    public DateOnly? Date { get; set; }

    public DateOnly? DateCome { get; set; }

    public int? Idpv { get; set; }

    public string? Fio { get; set; }

    public int? Code { get; set; }

    public int? Idstatus { get; set; }

    public virtual Pv? IdpvNavigation { get; set; }

    public virtual Status? IdstatusNavigation { get; set; }
}
