using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class ViewProduct
{
    public string? Article { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public int? Discount { get; set; }

    public string? Image { get; set; }

    public string? Category { get; set; }

    public string? Producer { get; set; }

    public string? Unit { get; set; }

    public int? Stock { get; set; }

    public decimal? FinalPrice { get; set; }

    public string? Supplier { get; set; }
}
