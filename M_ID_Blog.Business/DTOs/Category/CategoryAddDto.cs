using System.ComponentModel.DataAnnotations;

namespace M_ID_Blog.Business.DTOs.Category
{
    public class CategoryAddDto
    {
        [Required(ErrorMessage = "Kategori adı gerekli")]
        [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir")]
        public string Name { get; set; } = null!;
        
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string? Description { get; set; }
    }
}