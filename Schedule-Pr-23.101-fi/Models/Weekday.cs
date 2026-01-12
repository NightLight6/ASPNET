using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Schedule_Pr_23._101_fi.Models
{
    [Table("weekday")]
    public class Weekday
    {
        [Key]
        [Column("weekday_id")]
        public int WeekdayId { get; set; }
        [Column("name")]
        [Required]
        public string Name { get; set; } = null!;
    }
}
