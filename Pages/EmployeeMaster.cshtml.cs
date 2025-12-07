using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    [CheckSessionForPageAttributes]
    [RightsCheckForPages]
    public class EmployeeMasterModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
