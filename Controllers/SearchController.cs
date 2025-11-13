using Blog.Models;
using Blog.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Blog.Controllers
{
    [Authorize]
    public class SearchController : Controller
    {
        private readonly MyDbContext _db;

        public SearchController(MyDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return View(new SearchVM());
            var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            var users = _db.Users.Where(u => u.Username.Contains(query)).OrderBy(u => u.Username).ToList();
            var blogs = _db.BlogPosts.Include(b => b.User).Where(b => b.Title.Contains(query) && (b.IsPublic || b.UserId == currentUserId || _db.UserFollows.Any(f => f.FollowerId == currentUserId && f.FollowingId == b.UserId))).OrderByDescending(b => b.CreatedAt).ToList();
            var model = new SearchVM
            {
                Query = query,
                Users = users,
                Blogs = blogs
            };
            return View(model);
        }
    }
}