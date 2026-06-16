using Microsoft.AspNetCore.Mvc;

namespace EcommerceMVC.Controllers;

public class CheckoutController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult PlaceOrder(
        string fullName,
        string address,
        string city,
        string pincode,
        string paymentMethod)
    {
        ViewBag.FullName = fullName;
        ViewBag.Address = address;
        ViewBag.City = city;
        ViewBag.Pincode = pincode;
        ViewBag.PaymentMethod = paymentMethod;

        return View("Success");
    }
}