using System.ComponentModel.DataAnnotations;

namespace M_ID_Blog.Web.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad soyad gerekli")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
        [Display(Name = "Ad soyad")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "E-posta gerekli")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Parola gerekli")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Parola en az 8 karakter olmalı")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola")]
        public string Password { get; set; } = null!;

        [Compare(nameof(Password), ErrorMessage = "Parolalar aynı değil")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola (tekrar)")]
        public string ConfirmPassword { get; set; } = null!;
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-posta gerekli")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Parola gerekli")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola")]
        public string Password { get; set; } = null!;

        [Display(Name = "Beni hatırla")]
        public bool RememberMe { get; set; }
    }

    public class ProfileViewModel
    {
        public string? Email { get; set; }

        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
        [Display(Name = "Ad soyad")]
        public string? FullName { get; set; }

        [StringLength(500, ErrorMessage = "Hakkında en fazla 500 karakter olabilir")]
        [Display(Name = "Hakkında")]
        public string? Biography { get; set; }

        public string? ProfileImagePath { get; set; }

        [Display(Name = "Profil fotoğrafı")]
        public IFormFile? ProfileImage { get; set; }

        public bool IsAdmin { get; set; }
        public bool IsManager { get; set; }
    }
}
