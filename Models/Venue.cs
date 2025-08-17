using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventPlanningApp.Models
{
    [Table("Venues")]
    public class Venue
    {
        [Key]
        public int Id { get; set; }  // Ensure this matches with your database column name.

        [Required]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public string Capacity { get; set; }

        [Required]
        public string ImageUrl { get; set; }


     
    }
}
