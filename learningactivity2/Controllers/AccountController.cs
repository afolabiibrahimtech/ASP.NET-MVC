using Microsoft.AspNetCore.Mvc;
using learningactivity1.Models;

namespace learningactivity1.Controllers;

public class AccountController : Controller
{
    // login details for this activity
    private const string ValidUsername = "student";
    private const string ValidPassword = "Password123";

    [HttpGet]
    public IActionResult Login()
    {
        // if already logged in, go to profile
        if (HttpContext.Session.GetString("Username") != null)
        {
            return RedirectToAction("Index", "Profile");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // check username and password
        if (model.Username != ValidUsername || model.Password != ValidPassword)
        {
            ViewBag.ErrorMessage = "Invalid username or password.";
            return View(model);
        }

        // save username in session
        HttpContext.Session.SetString("Username", model.Username);
        TempData["SuccessMessage"] = "Login successful. Welcome, " + model.Username + "!";

        return RedirectToAction("Index", "Profile");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        // remove everything from session
        HttpContext.Session.Clear();
        TempData["SuccessMessage"] = "You have been logged out.";

        return RedirectToAction("Login");
    }
}