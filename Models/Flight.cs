using System;
using System.ComponentModel.DataAnnotations;

namespace Flight.Models
{
    public class Flight
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Flight Number")]
        public string? FlightNumber { get; set; }

        [Required]
        public string? From { get; set; }

        [Required]
        public string? To { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        // Added the Price column
        [Required]
        [DataType(DataType.Currency)]
        public decimal? Price { get; set; }

        public string? Slug
        {
            get
            {
                if (FlightNumber == null) return "";
                return FlightNumber.ToLower().Replace(" ", "-");
            }
        }
    }
}