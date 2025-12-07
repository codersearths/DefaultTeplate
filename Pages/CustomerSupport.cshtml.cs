using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    [CheckSessionForPageAttributes]
    [RightsCheckForPagesAttribute]
    public class CustomerSupportModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
