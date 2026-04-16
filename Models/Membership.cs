using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class Membership
{
    public Guid Id { get; set; }

    public Guid OrgId { get; set; }

    public Guid UserId { get; set; }

    public DateTime JoinedAt { get; set; }
    
    public MemberRole Role { get; set; }

    public virtual Organization Org { get; set; } = null!;

    public virtual UserProfile User { get; set; } = null!;
}

public enum MemberRole
{
    owner,
    member,
    client
}