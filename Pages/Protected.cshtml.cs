using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DescopeTestApp.Pages
{
    [Authorize(Policy = "CanadaOnly")]
    public class ProtectedModel : PageModel
    {
        public void OnGet()
        {

        }
    }
}
