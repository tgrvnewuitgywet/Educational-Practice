using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class OrdersProduct
{
    public int Id { get; set; }

    public string ArticleProduct { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal Amount { get; set; }

    public int IdOrder { get; set; }

    public virtual Product ArticleProductNavigation { get; set; } = null!;

    public virtual Order IdOrderNavigation { get; set; } = null!;
}
