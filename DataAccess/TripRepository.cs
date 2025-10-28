using Microsoft.Data.SqlClient;
using DataAccess.DTO;

namespace DataAccess
{
    public class TripRepository
    {
        //تعريف سلسلة الاتصال بقاعدة البيانات

        // Connection string to the database

        private readonly string _cs =
            "Server=tcp:mssql.stud.fhict.local,1433;Database=dbi573459;" +
            "User Id=dbi573459;Password=Nour1991123;" +
            "Encrypt=True;TrustServerCertificate=True;";

        // Method to retrieve all trips from the database
        public List<TripDTO> GetTrips()
        {
            //
            var trips = new List<TripDTO>();

            // إنشاء اتصال بقاعدة البيانات

            // Create a connection to the database
            using var conn = new SqlConnection(_cs);
            conn.Open();

            const string sql = @"
                SELECT TripId, Origin, Destination, StartTime, EndTime, CustomerId, VehicleId
                FROM dbo.Trips;";

            using var cmd = new SqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();


            // قراءة البيانات من قاعدة البيانات وتحويلها إلى كائنات TripDTO
            while (r.Read())
            {
                DateTime endTime = r.IsDBNull(r.GetOrdinal("EndTime"))
                    ? DateTime.MinValue
                    : (DateTime)r["EndTime"];

                // إضافة كائن TripDTO إلى القائمة
                trips.Add(new TripDTO
                {
                    TripId = Convert.ToInt32(r["TripId"]),
                    Origin = r["Origin"]?.ToString() ?? string.Empty,
                    Destination = r["Destination"]?.ToString() ?? string.Empty,
                    StartTime = Convert.ToDateTime(r["StartTime"]),
                    EndTime = endTime, // Now non-nullable
                    CustomerId = Convert.ToInt32(r["CustomerId"]),
                    VehicleId = Convert.ToInt32(r["VehicleId"])
                });
            }

            return trips;
        }
    }
}