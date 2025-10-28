using System;
using System.Collections.Generic;
using System.Linq;


namespace DataAccess.DTO
{
    public class TripDTO
    {
        public int TripId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public int VehicleId { get; set; }
    }
}
