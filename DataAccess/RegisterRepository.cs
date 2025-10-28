using DataAccess.DTO;
using Microsoft.Data.SqlClient;

namespace DataAccess
{
    public class RegisterRepository
    {
        // الاتصال بقاعدة بياناتك الجامعية
        private readonly string _connectionString =
            "Server=mssql.stud.fhict.local;Database=dbi573459;User Id=dbi573459;Password=Nour1991123;" +
            "Encrypt=True;TrustServerCertificate=True;";

        // إضافة مستخدم جديد إلى قاعدة البيانات
        public void AddUser(RegisterDTO registerDTO)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            // ملاحظة: الآن الأسماء تطابق الجدول الفعلي (FullName + PasswordHash)
            const string sql = @"
                INSERT INTO dbo.Customers (FullName, Email, PasswordHash)
                VALUES (@FullName, @Email, @PasswordHash);";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FullName", registerDTO.FirstName + " " + registerDTO.LastName);
            cmd.Parameters.AddWithValue("@Email", registerDTO.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", registerDTO.Password); // لاحقاً يمكننا تشفيرها

            cmd.ExecuteNonQuery();
        }

        // جلب مستخدم من قاعدة البيانات بناءً على البريد الإلكتروني
        public RegisterDTO GetUserByEmail(string email)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
                SELECT FullName, Email, PasswordHash
                FROM dbo.Customers
                WHERE Email = @Email;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var fullName = reader["FullName"].ToString();
                var nameParts = fullName.Split(' ', 2);
                string firstName = nameParts.Length > 0 ? nameParts[0] : "";
                string lastName = nameParts.Length > 1 ? nameParts[1] : "";

                return new RegisterDTO
                {
                    Email = reader["Email"].ToString(),
                    FirstName = firstName,
                    LastName = lastName,
                    Password = reader["PasswordHash"].ToString()
                };
            }

            return null;
        }
    }
}
