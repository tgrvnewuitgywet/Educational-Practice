using System;
using System.Collections.Generic;

namespace WpfApp1.model;

public partial class Supplier
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public virtual ICollection<ProducersSupplier> ProducersSuppliers { get; set; } = new List<ProducersSupplier>();
}
