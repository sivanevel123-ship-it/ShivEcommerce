using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Models;
using System.Text.Json;

namespace EcommerceMVC.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        var cartJson = HttpContext.Session.GetString("Cart");

        List<Product> cartItems = new();

        if (!string.IsNullOrEmpty(cartJson))
        {
            cartItems = JsonSerializer.Deserialize<List<Product>>(cartJson)
                        ?? new List<Product>();
        }

        return View(cartItems);
    }

    public IActionResult AddToCart(
        int id,
        string name,
        string description,
        decimal price,
        string imageUrl)
    {
        var cartJson = HttpContext.Session.GetString("Cart");

        List<Product> cartItems = new();

        if (!string.IsNullOrEmpty(cartJson))
        {
            cartItems = JsonSerializer.Deserialize<List<Product>>(cartJson)
                        ?? new List<Product>();
        }

        cartItems.Add(new Product
        {
            Id = id,
            Name = name,
            Description = description,
            Price = price,
            ImageUrl = imageUrl
        });

        HttpContext.Session.SetString(
            "Cart",
            JsonSerializer.Serialize(cartItems));

        return RedirectToAction(
            "Index",
            "Product");
    }
}