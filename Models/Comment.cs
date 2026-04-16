using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class Comment
{
    public Guid Id { get; set; }

    public Guid DeliverableId { get; set; }

    public Guid UserId { get; set; }

    public string Body { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Deliverable Deliverable { get; set; } = null!;

    public virtual UserProfile User { get; set; } = null!;
}
