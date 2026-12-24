using System.Security.Claims;
using AirlineBooking424.Data;
using AirlineBooking424.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirlineBooking424.Controllers;

public class AccountController(AirlineDbContext db, IPasswordHasher<Customer> hasher) : Controller
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Index()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return View(await db.Customers.AsNoTracking().SingleAsync(x => x.Id == id));
    }

    [Microsoft.AspNetCore.Authorization.Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var u = await db.Customers.AsNoTracking().SingleAsync(x => x.Id == id);
        return View(new ProfileModel { FullName = u.FullName, Email = u.Email });
    }

    [Microsoft.AspNetCore.Authorization.Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var email = model.Email.Trim().ToLowerInvariant();
        if (await db.Customers.AnyAsync(x => x.Email == email && x.Id != id)) { ModelState.AddModelError(nameof(model.Email), "Этот адрес уже используется."); return View(model); }
        var u = await db.Customers.SingleAsync(x => x.Id == id); u.FullName = model.FullName.Trim(); u.Email = email; await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public IActionResult Register() => View(new RegisterModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var email = model.Email.Trim().ToLowerInvariant();
        if (await db.Customers.AnyAsync(x => x.Email == email)) { ModelState.AddModelError(nameof(model.Email), "Этот адрес уже зарегистрирован."); return View(model); }
        var user = new Customer { FullName = model.FullName.Trim(), Email = email };
        user.PasswordHash = hasher.HashPassword(user, model.Password);
        db.Customers.Add(user); await db.SaveChangesAsync();
        await SignIn(user); return RedirectToAction("Index", "Home");
    }

    [HttpGet] public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(new LoginModel()); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await db.Customers.SingleOrDefaultAsync(x => x.Email == model.Email.Trim().ToLowerInvariant());
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
        { ModelState.AddModelError("", "Неверная почта или пароль."); return View(model); }
        await SignIn(user);
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync("AirlineCookie"); return RedirectToAction("Index", "Home"); }
    public IActionResult Denied() => Forbid();

    private async Task SignIn(Customer user)
    {
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.FullName), new Claim(ClaimTypes.Email, user.Email), new Claim(ClaimTypes.Role, user.Role) }, "AirlineCookie");
        await HttpContext.SignInAsync("AirlineCookie", new ClaimsPrincipal(identity));
    }
}
