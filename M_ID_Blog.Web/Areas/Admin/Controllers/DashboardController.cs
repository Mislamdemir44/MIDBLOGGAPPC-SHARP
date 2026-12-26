using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using M_ID_Blog.Business.Abstract;
using M_ID_Blog.DataAccess.Concrete.UnitOfWork;
using M_ID_Blog.Entities.Concrete;
using M_ID_Blog.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace M_ID_Blog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class DashboardController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IPostService _postService;
        private readonly UnitOfWork _unitOfWork;

        public DashboardController(UserManager<AppUser> userManager, IPostService postService, UnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _postService = postService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                CategoryCount = await _unitOfWork.Categories.CountAsync(c => c.IsActive),
                PostCount = await _unitOfWork.Posts.CountAsync(p => p.IsActive),
                CommentCount = await _unitOfWork.Comments.CountAsync(c => c.IsActive),
                UserCount = await _userManager.Users.CountAsync(),
                LatestPosts = await _postService.GetAllAsync()
            };
            
            viewModel.LatestPosts = viewModel.LatestPosts.Take(5).ToList();
            
            return View(viewModel);
        }
    }
}