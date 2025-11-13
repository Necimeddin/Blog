using Blog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace Blog.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly MyDbContext _db;
        public ProfileController(MyDbContext db)
        {
            _db = db;
        }

        public IActionResult MyProfile()
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var user = _db.Users.Include(u => u.BlogPosts).Include(u => u.Following).ThenInclude(f => f.Following).Include(u => u.Followers).ThenInclude(f => f.Follower).FirstOrDefault(u => u.Id == currentUserId);
            if (user == null) return NotFound("User not found");
            return View(user);
        }

        public IActionResult CreateBlog() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateBlog(BlogPost model)
        {
            if (!ModelState.IsValid) return View(model);
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            model.UserId = currentUserId;
            model.CreatedAt = DateTime.Now;
            model.Status = model.IsPublic ? BlogStatus.Public : BlogStatus.Private;
            _db.BlogPosts.Add(model);
            _db.SaveChanges();
            return RedirectToAction(nameof(MyProfile));
        }

        public IActionResult ViewProfile(int id)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var user = _db.Users.Include(u => u.BlogPosts).Include(u => u.Followers).ThenInclude(f => f.Follower).Include(u => u.Following).ThenInclude(f => f.Following).FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            bool isFollowing = _db.UserFollows.Any(f => f.FollowerId == currentUserId && f.FollowingId == id);
            var visibleBlogs = user.BlogPosts.Where(p => p.Status == BlogStatus.Public || p.UserId == currentUserId || (isFollowing && p.Status == BlogStatus.Private)).OrderByDescending(p => p.CreatedAt).ToList();
            ViewBag.CurrentUserId = currentUserId;
            ViewBag.IsFollowing = isFollowing;
            ViewBag.IsMyProfile = currentUserId == id;
            ViewBag.Blogs = visibleBlogs;
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Follow(int id)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (currentUserId == id) return BadRequest();
            var alreadyFollow = _db.UserFollows.FirstOrDefault(f => f.FollowerId == currentUserId && f.FollowingId == id);
            if (alreadyFollow == null)
            {
                _db.UserFollows.Add(new UserFollow
                {
                    FollowerId = currentUserId,
                    FollowingId = id
                });
                _db.SaveChanges();
            }
            return RedirectToAction("ViewProfile", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Unfollow(int id)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var follow = _db.UserFollows.FirstOrDefault(f => f.FollowerId == currentUserId && f.FollowingId == id);
            if (follow != null)
            {
                _db.UserFollows.Remove(follow);
                _db.SaveChanges();
            }
            return RedirectToAction("ViewProfile", new { id });
        }
    }
}