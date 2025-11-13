using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Blog.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İstifadəçi adı boş ola bilməz")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email boş ola bilməz")]
        [EmailAddress(ErrorMessage = "Email formatı yanlışdır")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifrə boş ola bilməz")]
        public string Password { get; set; }
        [NotMapped]
        [Compare("Password", ErrorMessage = "Şifrələr eyni deyil")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }

        public List<UserFollow> Following { get; set; }
        public List<UserFollow> Followers { get; set; }
        public List<BlogPost> BlogPosts { get; set; }   
        public bool IsBlocked { get; set; } = false;
    }
}