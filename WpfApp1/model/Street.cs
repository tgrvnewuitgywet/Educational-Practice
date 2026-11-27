using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class Street
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int IdCity { get; set; }

    public virtual City IdCityNavigation { get; set; } = null!;

    public virtual ICollection<PickupPoint> PickupPoints { get; set; } = new List<PickupPoint>();
}
