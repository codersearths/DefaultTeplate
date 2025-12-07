using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    [CheckSessionForPageAttributes]
    [RightsCheckForPages]
    public class RoleVsEmployeeModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
