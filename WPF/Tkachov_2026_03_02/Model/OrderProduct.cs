using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class OrderProduct
{
    public long Id { get; set; }

    public long AppOrderId { get; set; }

    public string AppProductArticle { get; set; } = null!;

    public int Quantity { get; set; }

    public virtual AppOrder AppOrder { get; set; } = null!;

    public virtual AppProduct AppProductArticleNavigation { get; set; } = null!;
}
