using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreDomain
{
    public class Trip
    {
        // field
        private TripType _tripType;

        private TripStatus _status;
        

        // property
        public TripType Type 
        { 
            get { return _tripType; }
        }
        public TripStatus Status
            { get { return _status; } }
        public int TripId { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public int CustomerId { get; private set; }
        public string Origin { get; private set; }
        public string Destination { get; private set; }

        public async Task<int> CalculateTripDistanceKmAsync(DistanceCalculator calculator)
        {
            return await calculator.CalculateDistanceAsync(Origin, Destination);
        }       

        public Vehicle AssignedVehicle {  get; private set; }

        public Trip AssignVehickleToTrip(Trip trip, List<Vehicle> vehicles, int passengerCount = 0, int cargoWeight = 0)
        {
            Func<Vehicle, bool> isSuitableVehicle = vehicle =>
                vehicle.Availability == VehicleAvailability.Available && // المركبة متاحة
                trip.Type switch
                {
                    TripType.passenger => (passengerCount < 4 && vehicle.Type == VehicleType.car) ||
                                          (passengerCount >= 5 && passengerCount <= 12 && vehicle.Type == VehicleType.miniBus) ||
                                          (passengerCount >= 13 && passengerCount <= 40 && vehicle.Type == VehicleType.CoachBus),
                    TripType.cargo => (cargoWeight < 1500 && vehicle.Type == VehicleType.SmallTruck) ||
                                      (cargoWeight >= 1500 && vehicle.Type == VehicleType.LargeTruck),
                    _ => false // إذا كان نوع الرحلة غير معروف
                };

            // البحث عن أول مركبة مناسبة باستخدام المنطق
            Vehicle? suitableVehicle = vehicles.FirstOrDefault(isSuitableVehicle);

            // إذا لم يتم العثور على مركبة مناسبة، ارمي استثناء
            if (suitableVehicle == null)
            {
                throw new InvalidOperationException("No suitable vehicle found for the trip.");
            }

            // تحديث حالة المركبة إلى "Booked"
            suitableVehicle.UpdateAvailability(VehicleAvailability.Booked);
            AssignedVehicle = suitableVehicle;

            // إرجاع نسخة جديدة من الرحلة مع تعيين المركبة المناسبة
            return new Trip(
                trip.TripId,
                trip.StartTime,
                trip.EndTime,
                trip.CustomerId,
                trip.Origin,
                trip.Destination,
                trip.Type,
                AssignedVehicle
            );
        }

        //constructor
        public Trip(int tripId, DateTime startTime, DateTime endTime, int customerId, string origin, string destination, TripType tripType , Vehicle suitableVehicle)
        {
            TripId = tripId;
            StartTime = startTime;
            EndTime = endTime;
            CustomerId = customerId;
            Origin = origin;
            Destination = destination;
            _tripType = tripType;
            _status = TripStatus.Scheduled; // Default status when a trip is created
            AssignedVehicle = suitableVehicle;
        }

    }
}
