using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using HealingShelter.Models;

namespace HealingShelter.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        // Inside AccountController.cs

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // --- MODIFIED: ADD SUCCESS MESSAGE ---
                    TempData["LoginSuccess"] = $"เข้าสู่ระบบสำเร็จ! ยินดีต้อนรับ, {model.Email}.";
                    // --- END MODIFIED ---
                    return RedirectToAction("Main", "Main");
                }
                else
                {
                    TempData["LoginError"] = "อีเมลหรือรหัสผ่านไม่ถูกต้อง";
                }
            }

            // If we reach here, something failed.
            // If TempData["LoginError"] was not set, set a generic error (optional)
            if (TempData["LoginError"] == null)
            {
                TempData["LoginError"] = "การล็อกอินล้มเหลว โปรดตรวจสอบข้อมูล";
            }

            return RedirectToAction("Main", "Main");
        }


        // --- Logout Logic (Confirm this action is in your AccountController.cs) ---
        // This handles signing out the user.
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["LogoutSuccess"] = "คุณออกจากระบบเรียบร้อยแล้ว";
            return RedirectToAction("Main", "Main");
        }
    }
}