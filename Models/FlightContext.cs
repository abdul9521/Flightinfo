using Microsoft.EntityFrameworkCore;

namespace Flight.Models
{
    public class FlightContext : DbContext
    {
        public FlightContext(DbContextOptions<FlightContext> options) : base(options)
        {
        }

        public DbSet<Flight> Flights { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data with new cities and prices
            modelBuilder.Entity<Flight>().HasData(
                new Flight { Id = 1, FlightNumber = "UA3321", From = "Chicago", To = "Paris", Date = new DateTime(2026, 3, 15), Price = 600m },
                new Flight { Id = 2, FlightNumber = "QA1078", From = "Tokyo", To = "Sydney", Date = new DateTime(2026, 4, 1), Price = 900m },
                new Flight { Id = 3, FlightNumber = "CA9087", From = "Rome", To = "Toronto", Date = new DateTime(2026, 6, 15), Price = 750m }
            );
        }
    }
}