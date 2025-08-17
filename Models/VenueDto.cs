
using System.ComponentModel.DataAnnotations;

namespace EventPlanningApp.Models
{
    public class VenueDto
    {
        [Required] 
        public required string Name { get; set; }
        public string Location { get; set; }
        public string Capacity { get; set; }
      
        public string ImageUrl { get; set; }
    }

}
