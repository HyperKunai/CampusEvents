using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CampusEvents.Controllers;

public class AccountController : Controller
{
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly SignInManager<ApplicationUser> _signInManager;

	public AccountController(
		UserManager<ApplicationUser> userManager,
		SignInManager<ApplicationUser> signInManager)
	{
		_userManager = userManager;
		_signInManager = signInManager;
	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult Register()
	{
		return View(new RegisterViewModel());
	}

	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting("account-post")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Register(RegisterViewModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var email = model.Email.Trim();
		var user = new ApplicationUser
		{
			UserName = email,
			Email = email,
			DisplayName = model.DisplayName.Trim()
		};

		var createResult = await _userManager.CreateAsync(user, model.Password);
		if (!createResult.Succeeded)
		{
			foreach (var error in createResult.Errors)
			{
				ModelState.AddModelError(string.Empty, error.Description);
			}

			return View(model);
		}
		
		await _signInManager.SignInAsync(user, isPersistent: false);

		return RedirectToAction("Index", "Events");
	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult Login(string? returnUrl = null)
	{
		ViewData["ReturnUrl"] = returnUrl;
		return View(new LoginViewModel());
	}

	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting("account-post")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
	{
		ViewData["ReturnUrl"] = returnUrl;

		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var email = model.Email.Trim();
		var result = await _signInManager.PasswordSignInAsync(email, model.Password, false, false);
		if (result.Succeeded)
		{
			if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
			{
				return Redirect(returnUrl);
			}

			return RedirectToAction("Index", "Events");
		}

		ModelState.AddModelError(string.Empty, "Invalid email or password.");
		return View(model);
	}

	[HttpPost]
	[Authorize]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Logout()
	{
		await _signInManager.SignOutAsync();
		return RedirectToAction("Index", "Home");
	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult AccessDenied()
	{
		return View();
	}
}