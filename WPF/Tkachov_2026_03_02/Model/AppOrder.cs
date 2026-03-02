using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class AppOrder
{
    public long Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public long PickupPointId { get; set; }

    public long ClientId { get; set; }

    public double Code { get; set; }

    public long OrderStatusId { get; set; }

    public virtual AppUser Client { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual OrderStatus OrderStatus { get; set; } = null!;

    public virtual PickupAddress PickupPoint { get; set; } = null!;
}
