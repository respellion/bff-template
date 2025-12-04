namespace Respellion.Traffic.Infrastructure.Models
{
    public class Info
    {
        public Guid Id { get; set; }
        public string RoadName { get; set; }
        public string Direction { get; set; }
        public string Condition { get; set; }
        public int AverageSpeed { get; set; } // in km/h
        public int DelayInMinutes { get; set; }
        public double DistanceAffected { get; set; } // in kilometers
        public string Location { get; set; } // Nearby city
        public DateTime LastUpdated { get; set; }
        public bool IsIncident { get; set; }
    }
}
