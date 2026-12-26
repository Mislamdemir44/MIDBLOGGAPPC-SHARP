using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using M_ID_Blog.Entities.Concrete;
using M_ID_Blog.Web.Areas.Admin.Models;

namespace M_ID_Blog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.OrderBy(u => u.CreatedDate).ToList();
            var userViewModels = new List<UserViewModel>();
            
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                
                userViewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    CreatedDate = user.CreatedDate,
                    IsActive = user.IsActive,
                    Roles = roles.ToList()
                });
            }
            
            return View(userViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();
                
            var userRoles = await _userManager.GetRolesAsync(user);
            
            var model = new UserEditViewModel
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                IsActive = user.IsActive,
                SelectedRoles = userRoles.ToList(),
                AllRoles = GetAllRoles()
            };
            
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                    return NotFound();
                    
                // An admin must not lock themselves out by accident.
                var isSelf = user.Id == _userManager.GetUserId(User);
                if (isSelf && (!model.IsActive || !model.SelectedRoles.Contains("Admin")))
                {
                    ModelState.AddModelError(string.Empty, "Kendi yönetici yetkinizi veya hesabınızı kapatamazsınız.");
                    model.AllRoles = GetAllRoles();
                    return View(model);
                }

                user.FullName = model.FullName;
                user.IsActive = model.IsActive;
                await _userManager.UpdateAsync(user);

                var validRoles = GetAllRoles();
                var selected = model.SelectedRoles.Where(validRoles.Contains).ToList();
                var current = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, current.Except(selected));
                await _userManager.AddToRolesAsync(user, selected.Except(current));

                // Makes role and status changes take effect on open sessions.
                if (!isSelf)
                    await _userManager.UpdateSecurityStampAsync(user);

                TempData["Message"] = "Kullanıcı güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            model.AllRoles = GetAllRoles();
            return View(model);
        }

        private List<string> GetAllRoles() =>
            _roleManager.Roles.Select(r => r.Name!).OrderBy(n => n).ToList();
    }
}
