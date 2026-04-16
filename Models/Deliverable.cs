using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class Deliverable
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Guid UploadedBy { get; set; }

    public string Title { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public DeliverableStatus Status { get; set; } = DeliverableStatus.pending;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Project Project { get; set; } = null!;

    public virtual UserProfile UploadedByNavigation { get; set; } = null!;
}

public enum DeliverableStatus
{
    pending,
    approved,
    revision_requested
}