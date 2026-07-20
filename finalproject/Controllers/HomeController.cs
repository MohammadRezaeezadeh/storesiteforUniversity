using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using finalproject.Data;
using finalproject.Models;
using finalproject.Services;

namespace finalproject.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly StaticTextService _texts;

    public HomeController(AppDbContext context, StaticTextService texts)
    {
        _context = context;
        _texts = texts;
    }

    public async Task<IActionResult> Index()
    {
        var featuredProducts = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Take(8)
            .ToListAsync();

        var sliders = await _context.SliderImages
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder)
            .ToListAsync();

        var latestNews = await _context.News
            .Include(n => n.Category)
            .Where(n => n.IsPublished)
            .OrderByDescending(n => n.CreatedAt)
            .Take(3)
            .ToListAsync();

        ViewBag.Sliders = sliders;
        ViewBag.LatestNews = latestNews;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(featuredProducts);
    }

    public async Task<IActionResult> About()
    {
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    public async Task<IActionResult> Contact()
    {
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            TempData["Error"] = "ایمیل معتبر وارد کنید";
            return RedirectToAction(nameof(Index));
        }

        var exists = await _context.NewsletterSubscribers
            .AnyAsync(s => s.Email == email && s.IsActive);

        if (!exists)
        {
            _context.NewsletterSubscribers.Add(new NewsletterSubscriber { Email = email });
            await _context.SaveChangesAsync();
            TempData["Success"] = "با موفقیت در خبرنامه عضو شدید!";
        }
        else
        {
            TempData["Success"] = "این ایمیل قبلاً عضو شده است.";
        }

        return RedirectToAction(nameof(Index));
    }
}
