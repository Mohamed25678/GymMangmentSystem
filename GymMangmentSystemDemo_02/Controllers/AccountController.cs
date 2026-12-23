using GymMangmentSystemDemo_02.Entites.identity;
using GymMangmentSystemDemo_02.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymMangmentSystemDemo_02.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser>userManager,SignInManager<ApplicationUser>signInManager)
                {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password , model.RememberMe, true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Account is Locked out Please Try Agin later");
                    return View(model);
                }
            }
            ModelState.AddModelError("", "Email or Password may be Invalid");
            return View(model);

            
        }
        [HttpPost,Authorize,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]

        public IActionResult AccessDenied() 
            => View();

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resultLink = Url.Action("ResetPassword", "Action", new
                {
                    email = model.Email,
                    token=token
                },Request.Scheme);


            }
            return RedirectToAction(nameof(CheckYourInbox));



        }
        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

       

            }
        }

    

