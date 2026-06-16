using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Models;

namespace EcommerceMVC.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Signup()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Signup(SignupViewModel model)
    {
        if (ModelState.IsValid)
        {
            UserStore.Users.Add(new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Username = model.Username,
                Password = model.Password
            });

            return RedirectToAction("Login");
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        var user = UserStore.Users.FirstOrDefault(x =>
            x.Username == model.Username &&
            x.Password == model.Password);

        if (user != null)
        {
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("Username", user.Username);

            return RedirectToAction("Index", "Product");
        }

        ViewBag.Message = "Invalid Username or Password";

        return View(model);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        return RedirectToAction("Login");
    }
}