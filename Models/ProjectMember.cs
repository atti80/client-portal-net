using System;
using System.Collections.Generic;

namespace ClientFlow.Api.Models;

public partial class ProjectMember
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Guid UserId { get; set; }

    public MemberRole Role { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual UserProfile User { get; set; } = null!;
}
