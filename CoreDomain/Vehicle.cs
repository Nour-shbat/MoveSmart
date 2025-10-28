using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreDomain
{
   public class Vehicle
    {
        
        public int VehicleId { get; private set; } 
        
        public VehicleType Type { get; private set; } // The type of vehicle
       // 
        public int? Capacity { get; private set; } 
      
        public int? CargoWeightKg { get; private set; }
        

        public int MileageKm { get;  set; } // Total kilometers driven

        public float DepreciationPct { get; private set; } // Depreciation percentage
        // Current availability status
        public VehicleAvailability Availability { get; private set; }
       

        public void UpdateAvailability(VehicleAvailability newStatus)
        {
            Availability = newStatus;
        }

        public List<Vehicle> GetAllVehicles(List<Vehicle> vehicles)
        {
            return vehicles;
        }
        
            
        
      
    }
}
