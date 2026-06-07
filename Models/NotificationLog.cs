using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace carservice_tracker_backend.Models;

[Table("notification_logs")]
public class NotificationLog
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("car_id")]
    public Guid? CarId { get; set; }

    [Column("service_log_id")]
    public Guid? ServiceLogId { get; set; }

    [Column("channel")]
    [MaxLength(20)]
    public string Channel { get; set; } = string.Empty;

    [Column("message")]
    [MaxLength(1000)]
    public string? Message { get; set; }

    [Column("sent_at")]
    public DateTime SentAt { get; set; }

    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = "sent";

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;
}
