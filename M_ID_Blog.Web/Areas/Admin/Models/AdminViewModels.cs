using M_ID_Blog.Business.DTOs.Post;
using System.ComponentModel.DataAnnotations;

namespace M_ID_Blog.Web.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        public int CategoryCount { get; set; }
        public int PostCount { get; set; }
        public int CommentCount { get; set; }
        public int UserCount { get; set; }
        public IList<PostListDto> LatestPosts { get; set; } = new List<PostListDto>();
    }

    public class UserViewModel
    {
        public string Id { get; set; } = null!;
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }

    public class UserEditViewModel
    {
        public string Id { get; set; } = null!;
        public string? Email { get; set; }

        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
        [Display(Name = "Ad soyad")]
        public string? FullName { get; set; }

        [Display(Name = "Hesap etkin")]
        public bool IsActive { get; set; }

        public List<string> SelectedRoles { get; set; } = new();
        public List<string> AllRoles { get; set; } = new();
    }
}
