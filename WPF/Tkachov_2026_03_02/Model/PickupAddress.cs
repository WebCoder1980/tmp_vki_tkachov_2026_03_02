using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class PickupAddress
{
    public long Id { get; set; }

    public string Address { get; set; } = null!;

    public virtual ICollection<AppOrder> AppOrders { get; set; } = new List<AppOrder>();
}
