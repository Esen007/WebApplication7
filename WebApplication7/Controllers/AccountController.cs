using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication7.Models;

namespace WebApplication7.Controllers;

public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim()
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            var roleResult = await userManager.AddToRoleAsync(user, "Student");
            if (!roleResult.Succeeded)
            {
                logger.LogError(
                    "Student рөлін тағайындау сәтсіз аяқталды: {Email}. Қателер: {Errors}",
                    user.Email,
                    string.Join(", ", roleResult.Errors.Select(error => error.Description)));

                var deleteResult = await userManager.DeleteAsync(user);
                if (!deleteResult.Succeeded)
                {
                    foreach (var error in deleteResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }

                ModelState.AddModelError(string.Empty, "Student рөлін тағайындау мүмкін болмады. Қайта көріңіз.");
                return View(model);
            }

            await signInManager.SignInAsync(user, isPersistent: false);
            logger.LogInformation("Жаңа Student тіркелді: {Email}", user.Email);
            return RedirectToAction("Index", "Users");
        }

        foreach (var error in result.Errors)
        {
            var message = error.Code == "DuplicateUserName" || error.Code == "DuplicateEmail"
                ? "Бұл email бұрын тіркелген. Басқа email қолданыңыз."
                : error.Description;
            ModelState.AddModelError(string.Empty, message);
        }

        logger.LogWarning("Тіркелу сәтсіз аяқталды: {Email}", model.Email);
        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            logger.LogInformation("Пайдаланушы кірді: {Email}", model.Email);
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Users");
        }

        ModelState.AddModelError(string.Empty, "Email немесе құпиясөз дұрыс емес.");
        logger.LogWarning("Кіру сәтсіз аяқталды: {Email}", model.Email);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var email = User.Identity?.Name;
        await signInManager.SignOutAsync();
        logger.LogInformation("Пайдаланушы жүйеден шықты: {Email}", email);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
