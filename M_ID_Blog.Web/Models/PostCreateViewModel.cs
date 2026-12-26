using M_ID_Blog.Business.DTOs.Category;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace M_ID_Blog.Web.Models
{
    public class PostCreateViewModel
    {
        [Required(ErrorMessage = "Başlık gerekli")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir")]
        public string Title { get; set; } = null!;
        
        [Required(ErrorMessage = "İçerik gerekli")]
        public string Content { get; set; } = null!;
        
        public IFormFile? Image { get; set; }
        
        public IFormFile? Video { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçin")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }
        
        public IList<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
    }
}