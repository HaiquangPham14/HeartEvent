using System;
using System.Collections.Generic;

namespace Repositories.Models;

public partial class HeartAdjustment
{
    public int Id { get; set; }

    public int AdminId { get; set; }

    public int? TargetUserId { get; set; }

    public int? TargetTeamId { get; set; }

    public int Amount { get; set; }

    public string? Reason { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Admin { get; set; } = null!;

    public virtual Team? TargetTeam { get; set; }

    public virtual User? TargetUser { get; set; }
}
