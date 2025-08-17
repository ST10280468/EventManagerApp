using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventPlanningApp.Models
{
    [Table("Bookings")]
    public class Booking
    {
        [Key]
        public int booking_id { get; set; }

        [Required(ErrorMessage = "Please select an event")]
        [Display(Name = "Event")]
        public int event_id { get; set; }

        [Required(ErrorMessage = "Please select a venue")]
        [Display(Name = "Venue")]
        public int id { get; set; }

        [Required(ErrorMessage = "Please select a booking date")]
        [Display(Name = "Booking Date")]
        [DataType(DataType.Date)]
        public DateTime booking_date { get; set; }

        [ForeignKey("event_id")]
        public virtual Event Event { get; set; }

        [ForeignKey("id")]
        public virtual Venue Venue { get; set; }
    }
}
