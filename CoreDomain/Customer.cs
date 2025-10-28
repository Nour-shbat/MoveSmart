

using System.ComponentModel.DataAnnotations;

namespace CoreDomain
{
    public class Customer

    {
        [Key]
        public int CustomerId { get; private set; }

        [Required]
        public string CustomerName { get; private set; } = string.Empty;

        [Required]
        public string Cpassword { get; private set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string CEmail { get; private set; } = string.Empty;
        [Phone]
        public string PhoneNumber { get; private set; } = string.Empty;

        public void RegisterCustomer(string customerName, string email, string cpassword, string phoneNumber)
        {
            // Create a new Customer object
            Customer newCustomer = new Customer
            {
                CustomerName = customerName,
                CEmail = email,
                Cpassword = cpassword,
                PhoneNumber = phoneNumber

            };


        }


    }
}

