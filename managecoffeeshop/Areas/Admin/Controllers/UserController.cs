using CKFinder.Connector;
using managecoffeeshop.Data;
using managecoffeeshop.Models;
using managecoffeeshop.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _datacontext;
        public UserController(UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager , ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _datacontext = context;
        }
        [Area("Admin")]
        public async Task<IActionResult> Index()
        {
            var role = await _userManager.Users.OrderByDescending(x=>x.Id).ToListAsync();
            
            return View(role);
        }
        
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new UserProfileViewModel
            {
                UserName = user.UserName,
                Email = user.Email,
                Roles = roles,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address

            };

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateInfo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var model = new UpdateUserViewModel
            {
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address= user.Address
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInfo(UpdateUserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Address = model.Address;


            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            TempData["success"] = "Cập nhật thông tin thành công";
            return RedirectToAction("Profile", "User", new { area = "Admin" });
        }
        public async Task<IActionResult> CustomerInfo()
        {
            var customers = await _datacontext.Customers.ToListAsync();

            // Nếu danh sách rỗng thì vẫn trả về View với danh sách trống (không nên trả về NotFound)
            return View(customers);
        }
    }
}
