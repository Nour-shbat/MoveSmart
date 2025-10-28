using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreDomain
{
    public class VehicleService
    {
        public List<Vehicle> GetAvailableVehicles(List<Vehicle> vehicles)
        {
            return vehicles.Where(v => v.Availability == VehicleAvailability.Available).ToList();
        }

        // check vehicle availability, available = true
        public bool CheckAvailability(Vehicle vehicle)
        {
            return vehicle.Availability == VehicleAvailability.Available;
        }

        public void UpdateMileage(Vehicle vehicle, int tripDistanceKm)
        {
            vehicle.MileageKm += tripDistanceKm;
        }
        // لحساب tripDistanceKm المضافة إلى المركبة من خلال المسافة المقطوعة بعد كل رحلة
        public void CalculateAndAddMileage(Vehicle vehicle, int tripDistanceKm)
        {
            vehicle.MileageKm += tripDistanceKm;
        }





        public void SendMaintenanceReminder(Vehicle vehicle)
        {
            if (vehicle.MileageKm > 10000) // مثال: إذا تجاوزت الكيلومترات 10,000
            {
                Console.WriteLine($"Reminder: Vehicle {vehicle.VehicleId} needs maintenance.");
            }
        }
    }
}
