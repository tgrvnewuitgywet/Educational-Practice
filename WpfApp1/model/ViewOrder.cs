using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class ViewOrder
{
    public int? Id { get; set; }

    public DateOnly? DateOrder { get; set; }

    public DateOnly? DateDelivery { get; set; }

    public int? IdUser { get; set; }

    public int? IdPickupPoint { get; set; }

    public int? IdStatus { get; set; }

    public string? Client { get; set; }

    public string? PickupPoint { get; set; }

    public string? Status { get; set; }

    public decimal? Total { get; set; }

    public int? ItemsCount { get; set; }
}
