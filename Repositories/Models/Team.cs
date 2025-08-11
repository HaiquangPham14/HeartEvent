using System;
using System.Collections.Generic;

namespace Repositories.Models;

public partial class Team
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? HeartCount { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<HeartAdjustment> HeartAdjustments { get; set; } = new List<HeartAdjustment>();

    public virtual ICollection<Heart> Hearts { get; set; } = new List<Heart>();
}
