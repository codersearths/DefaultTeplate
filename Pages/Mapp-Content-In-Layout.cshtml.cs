using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    [CheckSessionForPageAttributes]
    [RightsCheckForPages]
    public class Mapp_Content_In_LayoutModel : PageModel
    {
        public void OnGet()
        {

        }
    }
}
