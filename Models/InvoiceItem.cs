using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class InvoiceItem
{
    public Guid Id { get; set; }

    public Guid InvoiceId { get; set; }

    public string Description { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual Invoice Invoice { get; set; } = null!;
}
