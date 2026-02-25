using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class User
{
    public int UserId { get; set; }

    public int? Idrole { get; set; }

    public string? Fio { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public virtual Role? IdroleNavigation { get; set; }
}
