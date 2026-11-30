using Microsoft.AspNetCore.Mvc;
using learningactivity1.Data;

namespace learningactivity1.Controllers;

public class ProfileController : Controller
{
    public IActionResult Index()
    {
        // only logged in users can see this page
        string? username = HttpContext.Session.GetString("Username");

        if (username == null)
        {
            TempData["ErrorMessage"] = "You must be logged in to view your profile.";
            return RedirectToAction("Login", "Account");
        }

        ViewBag.Username = username;

        var courses = CourseRepository.GetAll();
        return View(courses);
    }
}