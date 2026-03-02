using System;
using System.Collections.Generic;

namespace Tkachov_2026_03_02.Model;

public partial class AppUser
{
    public long Id { get; set; }

    public long AppRoleId { get; set; }

    public string FullName { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<AppOrder> AppOrders { get; set; } = new List<AppOrder>();

    public virtual AppRole AppRole { get; set; } = null!;
}
