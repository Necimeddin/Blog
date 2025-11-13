using Blog.Models;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace Blog.ViewModels
{
    public class SearchVM
    {
        public string Query { get; set; }
        public List<User> Users { get; set; } = new List<User>();
        public List<BlogPost> Blogs { get; set; } = new List<BlogPost>();

    }
}