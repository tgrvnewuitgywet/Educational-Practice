using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class ProducersSupplier
{
    public int Id { get; set; }

    public string ArticleProduct { get; set; } = null!;

    public int IdSupplier { get; set; }

    public virtual Product ArticleProductNavigation { get; set; } = null!;

    public virtual Supplier IdSupplierNavigation { get; set; } = null!;
}
