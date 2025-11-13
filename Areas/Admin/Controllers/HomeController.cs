using Blog.Models;
using Blog.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Blog.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly MyDbContext _db;
        public HomeController(MyDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var model = new AdminDashboardVM
            {
                TotalUsers = _db.Users.Count(),
                TotalBlogs = _db.BlogPosts.Count(),
                BlockedUsers = _db.Users.Count(u => u.IsBlocked),
                RecentActivities = _db.BlogPosts.Include(b => b.User).OrderByDescending(b => b.CreatedAt).Take(5).Select(b => new ActivityItem
                {
                    Username = b.User.Username,
                    Action = "Yeni blog əlavə etdi",
                    Date = b.CreatedAt
                }).ToList()
            };
            return View(model);
        }
    }
}