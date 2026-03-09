using managecoffeeshop.Data;
using managecoffeeshop.Models;
using managecoffeeshop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Security.Claims;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    [Area("Admin")]
    
    public class AccountController : Controller
    {
        private UserManager<AppUserModel> _userManager;
        private SignInManager<AppUserModel> _signInManager;
        private readonly ApplicationDbContext _DataContext;
        private readonly RoleManager<IdentityRole> _roleManager;
        public  AccountController(SignInManager<AppUserModel> signInManager, UserManager<AppUserModel> userManager, ApplicationDbContext _Context, RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;  
            _DataContext = _Context;
            _roleManager = roleManager;
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();

            var result = new List<UserWithRoleVM>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(new UserWithRoleVM
                {
                    User = user,
                    Roles = roles
                });
            }

            return View(result);
        }


        
        public async Task<IActionResult> Login(string returnUrl)
        {

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }
        
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {
            if (ModelState.IsValid)
            {
                Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(loginVM.UserName,loginVM.Password, false,false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }
                ModelState.AddModelError("", "Invalid username hoặc password");
            }

            return View(loginVM);
        }

        [Area("Admin")]
        //[Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> CreateAsync()
        {
            var role = await _roleManager.Roles.OrderByDescending(x => x.Id).ToListAsync();
            ViewBag.Roles = new SelectList(role, "Id", "Name");
            return View();
        }
        [Area("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserModel user)
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");
            if (ModelState.IsValid)
            {
                AppUserModel newUser = new AppUserModel { UserName = user.UserName, Email = user.Email };
                IdentityResult result = await _userManager.CreateAsync(newUser, user.Password);
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(user.RoleId))
                    {
                        // 🔥 TÌM ROLE THEO ID
                        var role = await _roleManager.FindByIdAsync(user.RoleId);

                        if (role != null)
                        {
                            await _userManager.AddToRoleAsync(newUser, role.Name);
                        }
                    }

                        return RedirectToAction("index", "Account", new { area = "Admin" });
                }
                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(user);
        }
        [Area("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();


            return RedirectToAction("Index", "Home", new { area = "Admin" });

        }
        [Area("Admin")]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [Area("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email không tồn tại");
                return View(model);
            }

            // 🔐 Tạo token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // ✅ Encode token ĐÚNG CÁCH
            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token)
            );

            return RedirectToAction("ResetPassword", "Account", new
            {
                area = "Admin",
                email = model.Email,
                token = encodedToken
            });
        }

        [Area("Admin")]
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (email == null || token == null)
                return RedirectToAction("Login");

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }
        [Area("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "User không tồn tại");
                return View(model);
            }

            // 🔥 DECODE TOKEN (RẤT QUAN TRỌNG)
            var decodedToken = Encoding.UTF8.GetString(
                WebEncoders.Base64UrlDecode(model.Token)
            );

            var result = await _userManager.ResetPasswordAsync(
                user,
                decodedToken,
                model.Password
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Login", "Account", new { area = "Admin" });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
        
        //for admin
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.Roles.OrderByDescending(x => x.Id).ToListAsync();
            ViewBag.Roles = new SelectList(role, "Id", "Name");
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var model = new UpdateUserViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                Occupation = user.Occupation
                
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateUserViewModel model)
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
                return NotFound();

            user.UserName = model.UserName;
            user.Email = model.Email;
            user.Occupation = model.Occupation;

            // Cập nhật thông tin user
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            // ===== CẬP NHẬT ROLE =====
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Any())
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

            var newRole = await _roleManager.FindByIdAsync(model.RoleId);
            if (newRole != null)
                await _userManager.AddToRoleAsync(user, newRole.Name);

            TempData["success"] = "Cập nhật tài khoản thành công";
            return RedirectToAction("Index");
        }


    }
}
