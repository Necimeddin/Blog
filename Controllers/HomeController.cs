using Blog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Blog.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbContext _db;

        public HomeController(MyDbContext db)
        {
            _db = db;
        }
        public IActionResult Index(int page = 1)
        {
            int pageSize = 3; // səhifədə neçə blog görünsün
            IQueryable<BlogPost> query = _db.BlogPosts.Include(b => b.User).OrderByDescending(b => b.CreatedAt);
            // login olmamış
            if (!User.Identity.IsAuthenticated)
            {
                query = query.Where(b => b.Status == BlogStatus.Public);
            }
            else
            {
                int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var followingIds = _db.UserFollows.Where(f => f.FollowerId == currentUserId).Select(f => f.FollowingId).ToList();
                // Public bloglar + Follow etdiyin userlərin Private blogları
                query = query.Where(b => b.Status == BlogStatus.Public || (b.Status == BlogStatus.Private && followingIds.Contains(b.UserId)));
            }
            int totalBlogs = query.Count();
            var blogs = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalBlogs / pageSize);
            return View(blogs);
        }
    }
}