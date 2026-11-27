using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class Warehouse
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    public string ArticleProduct { get; set; } = null!;

    public virtual Product ArticleProductNavigation { get; set; } = null!;
}
