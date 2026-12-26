using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace M_ID_Blog.Business.DTOs.User
{
    public class UserUpdateDto
    {
        [Required]
        public string Id { get; set; } = null!;
        
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
        public string? FullName { get; set; }
        
        [StringLength(500, ErrorMessage = "Hakkında en fazla 500 karakter olabilir")]
        public string? Biography { get; set; }
        
        public IFormFile? ProfileImage { get; set; }
        
        public bool KeepExistingImage { get; set; } = true;
    }
}