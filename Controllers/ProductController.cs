using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Models;

namespace EcommerceMVC.Controllers;

public class ProductController : Controller
{
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        {
            return RedirectToAction("Login", "Account");
        }

        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Description = "Gaming Laptop",
                Price = 50000,
                ImageUrl = "/images/laptop.jpg"
            },

            new Product
            {
                Id = 2,
                Name = "Mobile Phone",
                Description = "Android Smartphone",
                Price = 15000,
                ImageUrl = "/images/mobile.jpg"
            },

            new Product
            {
                Id = 3,
                Name = "Headphones",
                Description = "Wireless Headphones",
                Price = 2500,
                ImageUrl = "/images/headphones.jpg"
            },

            new Product
            {
                Id = 4,
                Name = "Smart Watch",
                Description = "Fitness Smart Watch",
                Price = 3500,
                ImageUrl = "/images/smartwatch.jpg"
            },

            new Product
            {
                Id = 5,
                Name = "Camera",
                Description = "Digital Camera",
                Price = 25000,
                ImageUrl = "/images/camera.jpg"
            },

            new Product
            {
                Id = 6,
                Name = "Keyboard",
                Description = "Mechanical Keyboard",
                Price = 1800,
                ImageUrl = "/images/keyboard.jpg"
            },

            new Product
            {
                Id = 7,
                Name = "Mouse",
                Description = "Wireless Mouse",
                Price = 800,
                ImageUrl = "/images/mouse.jpg"
            },

            new Product
            {
                Id = 8,
                Name = "Bluetooth Speaker",
                Description = "Portable Speaker",
                Price = 2200,
                ImageUrl = "/images/speaker.jpg"
            }
        };

        return View(products);
    }
}