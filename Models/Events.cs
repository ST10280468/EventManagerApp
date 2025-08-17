using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventPlanningApp.Models
{
    [Table("Events")]
    public class Event
    {
        [Key]
        public int event_id { get; set; }

        [Required]
        [StringLength(100)]
        public string event_name { get; set; }

        [Required]
        public DateTime event_date { get; set; }

        [Required] // This must be above [StringLength] for validation to work correctly
        [StringLength(500)]
        public string event_description { get; set; }
    }
}
