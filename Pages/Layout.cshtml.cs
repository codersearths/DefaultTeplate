using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    [CheckSessionForPageAttributes]
    [RightsCheckForPages]
    public class LayoutModel : PageModel
    {
        public void OnGet(int? playlistid)
        {

            if (playlistid.HasValue)
            {
                HttpContext.Session.SetInt32("PlaylistId", playlistid.Value);
            }
        }
    }
}
