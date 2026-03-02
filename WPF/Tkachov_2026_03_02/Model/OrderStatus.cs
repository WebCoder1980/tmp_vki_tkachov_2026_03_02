using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class OrderStatus
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AppOrder> AppOrders { get; set; } = new List<AppOrder>();
}
