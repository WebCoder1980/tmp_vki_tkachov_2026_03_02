using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class Manufacturer
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AppProduct> AppProducts { get; set; } = new List<AppProduct>();
}
