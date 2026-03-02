using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class AppRole
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AppUser> AppUsers { get; set; } = new List<AppUser>();
}
