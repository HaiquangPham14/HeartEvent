using System;
using System.Collections.Generic;

namespace Repositories.Models;

public partial class Notification
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int SenderId { get; set; }

    public DateTime? ScheduledTime { get; set; }

    public DateTime? SentAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Sender { get; set; } = null!;
}
