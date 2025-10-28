using DataAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreDomain
{
    public class MoveSmartSystem
    {
        private List<Trip> _trips = new List<Trip>();
        public IReadOnlyList<Trip> Trips
        {
            get { return _trips; }    //.AsReadOnly();
        }   

        public int TripId { get; private set; }

        public MoveSmartSystem()
        {
            //TripRepository tripRepository = new TripRepository();
            //List<TripDTO> data = tripRepository.GetTrip();
            //foreach (var TripDTO in data)
            //{
            //    Trip trip = new Trip(
            //        TripDTO.TripId,
            //        TripDTO.StartTime,
            //        TripDTO.EndTime,
            //        TripDTO.CustomerId,
            //        TripDTO.Origin ,      
            //        TripDTO.Destination , 
            //        TripType.passenger     
            //    );
            //    _trips.Add(trip);
            //}
        }
    }
}
