using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class AppProduct
{
    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public double Cost { get; set; }

    public double MaxDiscount { get; set; }

    public long ManufacturerId { get; set; }

    public long SupplierId { get; set; }

    public long CategoryId { get; set; }

    public double CurrentDiscount { get; set; }

    public int StockQuantity { get; set; }

    public string Description { get; set; } = null!;

    public string? Image { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Supplier Supplier { get; set; } = null!;
}
