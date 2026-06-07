using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace carservice_tracker_backend.Models;

[Table("users")]
public class User
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("line_uid")]
    [MaxLength(128)]
    public string LineUid { get; set; } = string.Empty;

    [Column("display_name")]
    [MaxLength(255)]
    public string? DisplayName { get; set; }

    [Column("picture_url")]
    [MaxLength(500)]
    public string? PictureUrl { get; set; }

    [Column("phone")]
    [MaxLength(20)]
    public string? Phone { get; set; }

    [Column("line_messaging_uid")]
    [MaxLength(128)]
    public string? LineMessagingUid { get; set; }

    [Column("notify_enabled")]
    public bool NotifyEnabled { get; set; } = true;

    [Column("notify_days_before")]
    public int NotifyDaysBefore { get; set; } = 7;

    [Column("role")]
    [MaxLength(50)]
    public string Role { get; set; } = "user";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public ICollection<Car> Cars { get; set; } = new List<Car>();
}
