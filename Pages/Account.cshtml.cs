using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    [CheckSessionForPageAttributes]
    [RightsCheckForPagesAttribute]
    public class AccountModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
