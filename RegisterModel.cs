using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class RegisterModel : PageModel
{
    public void OnGet()
    {
        // Example usage of Context
        var userAgent = Context.Request.Headers["User-Agent"];
    }
}

<p>User Agent: @Model.CurrentContext.Request.Headers["User-Agent"]</p>
