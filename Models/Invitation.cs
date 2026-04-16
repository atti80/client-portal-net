using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class Invitation
{
    public Guid Id { get; set; }

    public Guid OrgId { get; set; }

    public string Email { get; set; } = null!;

    public string Token { get; set; } = null!;

    public MemberRole Role { get; set; }
    
    public InvitationStatus Status { get; set; } = InvitationStatus.pending;

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Organization Org { get; set; } = null!;
}

public enum InvitationStatus
{
    pending,
    accepted,
    expired
}