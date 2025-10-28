using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccess;

public class RegisterModel : PageModel
{
    private readonly RegisterRepository _repository;

    public RegisterModel()
    {
        _repository = new RegisterRepository();
    }

    [BindProperty]
    public string Email { get; set; }
    [BindProperty]
    public string FirstName { get; set; }
    [BindProperty]
    public string LastName { get; set; }
    [BindProperty]
    public string Password { get; set; }

    public string Message { get; set; }

    public void OnGet()
    {
        // عرض الصفحة
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // التحقق من البريد الإلكتروني المكرر
        var duplicateEmail = _repository.checkDuplicatEmail(Email);
        if (!string.IsNullOrEmpty(duplicateEmail))
        {
            Message = "This email is already registered.";
            return Page();
        }

        // إضافة المستخدم الجديد
        Message = _repository.AddNewUser(Email, FirstName, LastName, Password);
        return Page();
    }
}