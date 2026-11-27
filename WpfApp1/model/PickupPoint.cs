using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class PickupPoint
{
    public int Id { get; set; }

    public int PostalCode { get; set; }

    public int IdStreet { get; set; }

    public int NumberHome { get; set; }

    public virtual Street IdStreetNavigation { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
