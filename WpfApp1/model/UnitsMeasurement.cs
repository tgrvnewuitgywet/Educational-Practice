using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class UnitsMeasurement
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
