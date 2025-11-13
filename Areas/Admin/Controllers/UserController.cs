using Blog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Blog.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly MyDbContext _db;
        public UserController(MyDbContext db) => _db = db;

        public IActionResult Index()
        {
            var users = _db.Users.ToList();
            return View(users);
        }

        public IActionResult Block(int id)
        {
            var user = _db.Users.Find(id);
            if (user != null)
            {
                user.IsBlocked = true;
                _db.SaveChanges();
                TempData["Message"] = $"{user.Username} bloklandı.";
            }
            return RedirectToAction("Index");
        }

        public IActionResult Unblock(int id)
        {
            var user = _db.Users.Find(id);
            if (user != null)
            {
                user.IsBlocked = false;
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Blogs(int id)
        {
            var user = _db.Users.Include(u => u.BlogPosts).FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            foreach (var blog in user.BlogPosts)
            {
                Console.WriteLine($"BlogId: {blog.Id}, Title: {blog.Title}, Status: {blog.Status}, IsPublic: {blog.IsPublic}");
            }
            return View(user.BlogPosts);
        }

        public IActionResult SetStatus(int blogId, string status)
        {
            var blog = _db.BlogPosts.Find(blogId);
            if (blog == null) return NotFound();
            if (!Enum.TryParse<BlogStatus>(status, out var parsedStatus)) parsedStatus = BlogStatus.Public;
            blog.Status = parsedStatus;
            _db.SaveChanges();
            return RedirectToAction("Blogs", new { id = blog.UserId });
        }
    }
}