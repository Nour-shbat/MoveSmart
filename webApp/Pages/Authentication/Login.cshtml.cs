using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccess;

namespace webApp.Pages.Authentication
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginInputModel Login { get; set; }

        public string ErrorMessage { get; private set; }

        public void OnGet()
        {
            // يمكن استخدام هذه الدالة لتحميل أي بيانات عند فتح الصفحة
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // تحقق من بيانات تسجيل الدخول
            var repository = new RegisterRepository();
            var user = repository.GetUserByEmail(Login.Email);

            if (user == null || user.Password != Login.Password)
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }

            // تسجيل الدخول ناجح
            return RedirectToPage("/Index");
        }
    }
    // 
    public class LoginInputModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
