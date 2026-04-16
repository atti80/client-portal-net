using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class Project
{
    public Guid Id { get; set; }

    public Guid OrgId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.active;

    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Deliverable> Deliverables { get; set; } = new List<Deliverable>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual Organization Org { get; set; } = null!;

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
}

public enum ProjectStatus
{
    active,
    completed,
    archived
}