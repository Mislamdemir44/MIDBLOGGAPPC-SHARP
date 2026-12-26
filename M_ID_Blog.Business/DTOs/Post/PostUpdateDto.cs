using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace M_ID_Blog.Business.DTOs.Post
{
    public class PostUpdateDto
    {
        [Required]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Başlık gerekli")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir")]
        public string Title { get; set; } = null!;
        
        [Required(ErrorMessage = "İçerik gerekli")]
        public string Content { get; set; } = null!;
        
        public IFormFile? Image { get; set; }
        
        public IFormFile? Video { get; set; }
        
        public bool KeepExistingImage { get; set; } = true;
        
        public bool KeepExistingVideo { get; set; } = true;
        
        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçin")]
        public int CategoryId { get; set; }
        
        public string UserId { get; set; } = null!;
        
        public bool IsActive { get; set; }
    }
}