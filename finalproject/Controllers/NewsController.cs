using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using finalproject.Data;
using finalproject.Services;

namespace finalproject.Controllers;

public class NewsController : Controller
{
    private readonly AppDbContext _context;
    private readonly StaticTextService _texts;

    public NewsController(AppDbContext context, StaticTextService texts)
    {
        _context = context;
        _texts = texts;
    }

    public async Task<IActionResult> Index(int? categoryId)
    {
        var query = _context.News
            .Include(n => n.Category)
            .Where(n => n.IsPublished)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(n => n.NewsCategoryId == categoryId.Value);

        var news = await query.OrderByDescending(n => n.CreatedAt).ToListAsync();
        var categories = await _context.NewsCategories
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        ViewBag.Categories = categories;
        ViewBag.SelectedCategory = categoryId;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(news);
    }

    public async Task<IActionResult> Details(int id)
    {
        var news = await _context.News
            .Include(n => n.Category)
            .FirstOrDefaultAsync(n => n.Id == id && n.IsPublished);

        if (news == null) return NotFound();

        var relatedNews = await _context.News
            .Include(n => n.Category)
            .Where(n => n.NewsCategoryId == news.NewsCategoryId && n.Id != news.Id && n.IsPublished)
            .Take(3)
            .ToListAsync();

        ViewBag.RelatedNews = relatedNews;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(news);
    }
}
