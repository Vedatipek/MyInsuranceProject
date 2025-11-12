using System;
using System.ComponentModel.DataAnnotations;

namespace YourNamespace.Models
{
    public class Insuree
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public int CarYear { get; set; }

        [Required]
        public string CarMake { get; set; }

        [Required]
        public string CarModel { get; set; }

        public bool DUI { get; set; } // True if user had a DUI

        [Required]
        public int SpeedingTickets { get; set; } // Number of tickets

        [Required]
        public string CoverageType { get; set; } // "Full" or "Liability"

        public decimal Quote { get; set; } // Calculated insurance quote
    }
}
