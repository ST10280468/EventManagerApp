using System.ComponentModel.DataAnnotations;

namespace EventPlanningApp.Models
{
     
        public class BookingDto
        {
        
        [Required]
        public DateTime BookingDate { get; set; }

        // Foreign Key for Event
        [Required]
        public int EventId { get; set; }
        [Required]
        public required Event Event { get; set; } // Navigation property

            // Foreign Key for Venue
            public int VenueId { get; set; }
            public required Venue Venue { get; set; } // Navigation property
        }
    }


