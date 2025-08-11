using System;
using System.Collections.Generic;

namespace Repositories.Models;

public partial class Heart
{
    public int Id { get; set; }

    public int SenderId { get; set; }

    public int? ReceiverUserId { get; set; }

    public int? ReceiverTeamId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Team? ReceiverTeam { get; set; }

    public virtual User? ReceiverUser { get; set; }

    public virtual User Sender { get; set; } = null!;
}
