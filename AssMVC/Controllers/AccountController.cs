using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_project.Abstractions;
using GymManagementSystem.Models;
using MVC_project.MailHelper;
using MVC_project.Models;

namespace MVC_project.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IEmailService emailService;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailService emailService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.emailService = emailService;
        }
        public IActionResult login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var result = await signInManager.PasswordSignInAsync(user, model.password, model.RememberMe, true);
                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Your Account is locked, Try again later");
                    return View();
                }
            }
            else if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Email or Password");
                return View();
            }
            return View();
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(login));
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                // Generate the token 
                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                // Create the reset link
                var resetLink = Url.ActionLink("ResetPassword", "Account", new { email = model.Email, token });

                // Send Email
                await emailService.SendEmail(new MailHelper.Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmailTemplate.ResetPassword(user.FirstName, resetLink!)
                });
            }
            return RedirectToAction(nameof(CheckYourInbox));
        }

        public IActionResult CheckYourInbox()
        {
            return View();
        }

        public IActionResult ResetPassword(string email, string token)
        {
            if (email is null || token is null)
                return BadRequest();

            return View(new ResetPasswordViewModel()
            {
                Email = email,
                Token = token
            });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is null)
                return RedirectToAction(nameof(login));

            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password Changed Successfully";
                return RedirectToAction(nameof(login));
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
