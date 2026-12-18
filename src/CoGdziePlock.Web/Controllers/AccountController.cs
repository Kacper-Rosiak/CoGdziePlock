using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoGdziePlock.Web.Controllers
{
    // Rejestracja, logowanie i wylogowanie
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: Account/Login
        public IActionResult Login(string? returnUrl)
        {
            LoginViewModel model = new LoginViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // lockoutOnFailure: true – po 5 błędnych hasłach konto jest blokowane na 15 minut
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                // przekierowujemy tylko na adresy w naszej aplikacji (ochrona przed „open redirect”)
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Konto jest zablokowane. Spróbuj ponownie później lub skontaktuj się z administratorem.");
            }
            else
            {
                // ten sam komunikat dla złego e-maila i złego hasła – nie zdradzamy, czy konto istnieje
                ModelState.AddModelError(string.Empty, "Nieprawidłowy adres e-mail lub hasło.");
            }
            return View(model);
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!model.AcceptTerms)
            {
                ModelState.AddModelError("AcceptTerms", "Aby założyć konto, zaakceptuj regulamin.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            AppUser user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                RegisteredDate = DateTime.Now
            };

            // CreateAsync zapisuje hasło w postaci zaszyfrowanego skrótu (hash)
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "user");
                await _signInManager.SignInAsync(user, isPersistent: false);

                TempData["Success"] = "Witaj, " + user.FirstName + "! Konto zostało utworzone.";
                return RedirectToAction("Index", "Home");
            }

            // błędy z Identity, np. zajęty adres e-mail albo za słabe hasło
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // Strona wyświetlana, gdy użytkownik nie ma uprawnień
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
