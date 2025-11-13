using System;
using System.Collections.Generic;

namespace Blog.ViewModels
{
    public class AdminDashboardVM
    {
        public int TotalUsers { get; set; }
        public int TotalBlogs { get; set; }
        public int BlockedUsers { get; set; }

        public List<ActivityItem> RecentActivities { get; set; } = new List<ActivityItem>();
    }

    public class ActivityItem
    {
        public string Username { get; set; }
        public string Action { get; set; }
        public DateTime Date { get; set; }
    }
}