using System;
using System.Collections.Generic;

namespace Repositories.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string Role { get; set; } = null!;

    public int? HeartCount { get; set; }

    public int? TeamId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? AvatarUrl { get; set; }

    public virtual ICollection<HeartAdjustment> HeartAdjustmentAdmins { get; set; } = new List<HeartAdjustment>();

    public virtual ICollection<HeartAdjustment> HeartAdjustmentTargetUsers { get; set; } = new List<HeartAdjustment>();

    public virtual ICollection<Heart> HeartReceiverUsers { get; set; } = new List<Heart>();

    public virtual ICollection<Heart> HeartSenders { get; set; } = new List<Heart>();

    public virtual ICollection<Message> MessageReceivers { get; set; } = new List<Message>();

    public virtual ICollection<Message> MessageSenders { get; set; } = new List<Message>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
