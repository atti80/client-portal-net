using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class Invoice
{
    public Guid Id { get; set; }

    public Guid OrgId { get; set; }

    public Guid? ProjectId { get; set; }

    public string Number { get; set; } = null!;

    public decimal Total { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();

    public virtual Organization Org { get; set; } = null!;

    public virtual Project? Project { get; set; }
}
