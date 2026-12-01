using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WtLab5Music.Razor.Pages;

public class ErrorModel : PageModel
{
    public int HttpStatusCode { get; private set; } = 500;

    public void OnGet(int statusCode = 500)
    {
        HttpStatusCode = statusCode;
    }
}
