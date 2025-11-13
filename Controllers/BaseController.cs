using Blog.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Blog.Controllers
{
    public class BaseController : Controller
    {
        protected readonly MyDbContext _db;

        public BaseController(MyDbContext db)
        {
            _db = db;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (User.Identity.IsAuthenticated)
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var currentUser = await _db.Users.FindAsync(currentUserId);

                if (currentUser != null && currentUser.IsBlocked)
                {
                    // 🔒 Əgər user bloklanıbsa — çıxış etdir və Blocked səhifəsinə yönləndir
                    await HttpContext.SignOutAsync("CookieAuth");
                    context.Result = RedirectToAction("Blocked", "Account");
                    return;
                }
            }
            await next();
        }
    }
}