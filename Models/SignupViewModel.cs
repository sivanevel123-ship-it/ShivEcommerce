using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models;

public class SignupViewModel
{
    [Required]
    public string FullName { get; set; } = "";

    [Required]
    public string Email { get; set; } = "";

    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}