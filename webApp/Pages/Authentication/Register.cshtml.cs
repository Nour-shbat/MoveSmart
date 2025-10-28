using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccess;
using DataAccess.DTO;

namespace webApp.Pages.Authentication
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public CustomerModel Customer { get; set; }

        public string UserAgent { get; private set; }

        public void OnGet()
        {
            UserAgent = Request.Headers["User-Agent"].ToString();
        }

        public void OnPost()
        {
            UserAgent = Request.Headers["User-Agent"].ToString();

            // تحويل بيانات النموذج إلى DTO
            var registerDTO = new RegisterDTO
            {
                Email = Customer.Email,
                FirstName = Customer.FirstName,
                LastName = Customer.LastName,
                Password = Customer.Password
            };

            // استدعاء المستودع لحفظ العميل
            var repository = new RegisterRepository();
            repository.AddUser(registerDTO);
        }
    }

    public class CustomerModel
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Password { get; set; }
    }
}