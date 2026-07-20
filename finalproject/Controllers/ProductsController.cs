using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using finalproject.Data;
using finalproject.Models;
using finalproject.Services;
using finalproject.ViewModels;

namespace finalproject.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _context;
    private readonly StaticTextService _texts;

    private readonly UserManager<IdentityUser> _userManager;

    public ProductsController(AppDbContext context, StaticTextService texts, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _texts = texts;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int? categoryId, string? search, string? sort)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));

        query = sort switch
        {
            "price_low" => query.OrderBy(p => p.Price),
            "price_high" => query.OrderByDescending(p => p.Price),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var products = await query.Include(p => p.Comments.Where(c => c.IsApproved)).ToListAsync();
        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        var ratings = products.ToDictionary(
            p => p.Id,
            p => p.Comments.Any() ? Math.Round(p.Comments.Average(c => c.Rating), 1) : 0.0);

        ViewBag.Categories = categories;
        ViewBag.Texts = await _texts.GetAllAsync();
        ViewBag.Ratings = ratings;
        ViewBag.SelectedCategory = categoryId;
        ViewBag.Search = search;
        ViewBag.Sort = sort;

        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images.OrderBy(i => i.SortOrder))
            .Include(p => p.Specs.OrderBy(s => s.SortOrder))
            .Include(p => p.Comments.Where(c => c.IsApproved).OrderByDescending(c => c.CreatedAt))
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (product == null) return NotFound();

        var relatedProducts = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id && p.IsActive)
            .Take(4)
            .ToListAsync();

        var avgRating = product.Comments.Any() ? product.Comments.Average(c => c.Rating) : 0;

        ViewBag.RelatedProducts = relatedProducts;
        ViewBag.AvgRating = Math.Round(avgRating, 1);
        ViewBag.Texts = await _texts.GetAllAsync();

        return View(product);
    }

    public async Task<IActionResult> Category(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == id && p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        ViewBag.Category = category;
        ViewBag.Categories = categories;
        ViewBag.Texts = await _texts.GetAllAsync();

        return View("Index", products);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int productId, int rating, string text)
    {
        var userId = _userManager.GetUserId(User);
        var user = await _userManager.GetUserAsync(User);

        var comment = new Comment
        {
            ProductId = productId,
            UserId = userId!,
            UserName = user?.UserName ?? "",
            Rating = rating,
            Text = text,
            IsApproved = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        TempData["Success"] = "نظر شما با موفقیت ثبت شد و پس از تایید نمایش داده خواهد شد.";
        return RedirectToAction(nameof(Details), new { id = productId });
    }
}
