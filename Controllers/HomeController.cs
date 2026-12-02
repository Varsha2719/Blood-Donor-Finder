using Microsoft.AspNetCore.Mvc;

namespace BloodDonorFinder.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}