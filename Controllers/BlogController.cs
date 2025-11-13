using Blog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;

namespace Blog.Controllers
{
    public class BlogController : Controller
    {
        private readonly MyDbContext _db;
        public BlogController(MyDbContext db)
        {
            _db = db;
        }

        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            var post = _db.BlogPosts.Include(p => p.User).FirstOrDefault(p => p.Id == id);
            if (post == null) return NotFound();
            return View(post);
        }

        [Authorize]
        public IActionResult Edit(int id)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var blog = _db.BlogPosts.FirstOrDefault(b => b.Id == id && b.UserId == currentUserId);
            if (blog == null) return NotFound();
            return View(blog);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BlogPost model)
        {
            if (!ModelState.IsValid) return View(model);
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var blog = _db.BlogPosts.FirstOrDefault(b => b.Id == model.Id && b.UserId == currentUserId);
            if (blog == null) return NotFound();
            blog.Title = model.Title;
            blog.Content = model.Content;
            blog.Status = model.IsPublic ? BlogStatus.Public : BlogStatus.Private;
            _db.SaveChanges();
            return RedirectToAction("MyProfile", "Profile");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var blog = _db.BlogPosts.FirstOrDefault(b => b.Id == id && b.UserId == currentUserId);
            if (blog == null) return NotFound();
            _db.BlogPosts.Remove(blog);
            _db.SaveChanges();
            return RedirectToAction("MyProfile", "Profile");
        }
    }
}