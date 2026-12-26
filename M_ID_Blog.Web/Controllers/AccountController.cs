using M_ID_Blog.Business.Helpers;
using M_ID_Blog.Entities.Concrete;
using M_ID_Blog.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace M_ID_Blog.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IWebHostEnvironment _environment;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
                
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName
                };
                
                var result = await _userManager.CreateAsync(user, model.Password);
                
                if (result.Succeeded)
                {
                    // Add user to role "User"
                    await _userManager.AddToRoleAsync(user, "User");
                    
                    // Sign in the user
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    
                    return RedirectToAction("Index", "Home");
                }
                
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            
            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
                
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user is { IsActive: false })
                {
                    ModelState.AddModelError(string.Empty, "Bu hesap kapatılmış.");
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
                    
                if (result.Succeeded)
                {
                    return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, result.IsLockedOut
                        ? "Çok fazla hatalı deneme yapıldı. Birkaç dakika sonra tekrar deneyin."
                        : "E-posta veya parola hatalı.");
                    return View(model);
                }
            }
            
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var model = new ProfileViewModel
            {
                Email = user.Email,
                FullName = user.FullName,
                Biography = user.Biography,
                ProfileImagePath = user.ProfileImagePath,
                IsAdmin = await _userManager.IsInRoleAsync(user, "Admin"),
                IsManager = await _userManager.IsInRoleAsync(user, "Manager")
            };
            
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var error = FileHelper.Validate(model.ProfileImage, UploadKind.Image);
            if (error != null)
                ModelState.AddModelError(nameof(model.ProfileImage), error);

            if (!ModelState.IsValid)
            {
                model.Email = user.Email;
                model.ProfileImagePath = user.ProfileImagePath;
                return View(model);
            }

            user.FullName = model.FullName;
            user.Biography = model.Biography;
            if (model.ProfileImage is { Length: > 0 })
            {
                var oldPath = user.ProfileImagePath;
                user.ProfileImagePath = await FileHelper.SaveFileAsync(model.ProfileImage, "users", UploadKind.Image, _environment);
                FileHelper.DeleteFile(oldPath, _environment);
            }

            await _userManager.UpdateAsync(user);
            TempData["Message"] = "Profiliniz güncellendi.";
            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl!);
            else
                return RedirectToAction("Index", "Home");
        }
    }
}