using System;
using System.Collections.Generic;

namespace ZD3.ModelsDB;

public partial class Role
{
    public int Idrole { get; set; }

    public string? NameRole { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
