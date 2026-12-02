using BloodDonorFinder.Data;
using BloodDonorFinder.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonorFinder.Controllers;

public class DonorController : Controller
{
    private readonly DonorRepository _repo;
    public DonorController(DonorRepository repo) => _repo = repo;

    public IActionResult Index(string? bloodGroup, string? city)
    {
        ViewBag.BloodGroup = bloodGroup;
        ViewBag.City = city;
        return View(_repo.GetAll(bloodGroup, city));
    }

    [HttpGet]
    public IActionResult Register() => View(new Donor());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(Donor donor)
    {
        if (!ModelState.IsValid) return View(donor);
        _repo.Add(donor);
        TempData["Msg"] = "Donor successfully register ho gaya!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _repo.Delete(id);
        TempData["Msg"] = "Donor delete ho gaya.";
        return RedirectToAction(nameof(Index));
    }
}