using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class Product
{
    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int IdUnit { get; set; }

    public decimal Price { get; set; }

    public int IdProducer { get; set; }

    public int IdCategory { get; set; }

    public int Discount { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public virtual Category IdCategoryNavigation { get; set; } = null!;

    public virtual Producer IdProducerNavigation { get; set; } = null!;

    public virtual UnitsMeasurement IdUnitNavigation { get; set; } = null!;

    public virtual ICollection<OrdersProduct> OrdersProducts { get; set; } = new List<OrdersProduct>();

    public virtual ICollection<ProducersSupplier> ProducersSuppliers { get; set; } = new List<ProducersSupplier>();

    public virtual Warehouse? Warehouse { get; set; }
}
