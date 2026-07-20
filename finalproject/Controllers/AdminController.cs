using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using finalproject.Data;
using finalproject.Models;
using finalproject.Services;

namespace finalproject.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;
    private readonly StaticTextService _texts;
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(AppDbContext context, StaticTextService texts, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _texts = texts;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.CategoryCount = await _context.Categories.CountAsync();
        ViewBag.OrderCount = await _context.Orders.CountAsync();
        ViewBag.UserCount = await _userManager.Users.CountAsync();
        ViewBag.NewsCount = await _context.News.CountAsync();
        ViewBag.CommentCount = await _context.Comments.CountAsync();
        ViewBag.TicketCount = await _context.Tickets.CountAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    // Products
    public async Task<IActionResult> Products()
    {
        var products = await _context.Products.Include(p => p.Category).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(products);
    }

    public async Task<IActionResult> CreateProduct()
    {
        ViewBag.Categories = await _context.Categories.ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(Product model)
    {
        if (ModelState.IsValid)
        {
            model.CreatedAt = DateTime.UtcNow;
            _context.Products.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Products));
        }

        ViewBag.Categories = await _context.Categories.ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        ViewBag.Categories = await _context.Categories.ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(int id, Product model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Products));
        }

        ViewBag.Categories = await _context.Categories.ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            product.IsActive = false;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Products));
    }

    // Categories
    public async Task<IActionResult> Categories()
    {
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(categories);
    }

    public async Task<IActionResult> CreateCategory()
    {
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(Category model)
    {
        if (ModelState.IsValid)
        {
            _context.Categories.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(int id, Category model)
    {
        if (id != model.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    // Static Texts
    public async Task<IActionResult> StaticTexts()
    {
        var texts = await _context.StaticTexts.ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(texts);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateText(int id, string value)
    {
        var text = await _context.StaticTexts.FindAsync(id);
        if (text != null)
        {
            text.Value = value;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(StaticTexts));
    }

    // Users
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var userRoles = new List<dynamic>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userRoles.Add(new
            {
                User = user,
                Roles = string.Join(", ", roles),
                IsAdmin = roles.Contains("Admin")
            });
        }

        ViewBag.UserRoles = userRoles;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            // Don't allow deleting yourself
            if (user.UserName == "admin")
            {
                TempData["Error"] = "امکان حذف کاربر ادمین وجود ندارد";
                return RedirectToAction(nameof(Users));
            }

            await _userManager.DeleteAsync(user);
        }
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdmin(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
            }
            else
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
        }
        return RedirectToAction(nameof(Users));
    }

    // Orders
    public async Task<IActionResult> Orders(string? status)
    {
        var query = _context.Orders.Include(o => o.User).AsQueryable();
        if (!string.IsNullOrEmpty(status))
            query = query.Where(o => o.Status == status);
        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        ViewBag.Status = status;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(orders);
    }

    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, string status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            order.Status = status;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    // News Categories
    public async Task<IActionResult> NewsCategories()
    {
        var categories = await _context.NewsCategories.OrderBy(c => c.SortOrder).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(categories);
    }

    public async Task<IActionResult> CreateNewsCategory()
    {
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNewsCategory(NewsCategory model)
    {
        if (ModelState.IsValid)
        {
            _context.NewsCategories.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NewsCategories));
        }
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    public async Task<IActionResult> EditNewsCategory(int id)
    {
        var category = await _context.NewsCategories.FindAsync(id);
        if (category == null) return NotFound();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditNewsCategory(int id, NewsCategory model)
    {
        if (id != model.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NewsCategories));
        }
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNewsCategory(int id)
    {
        var category = await _context.NewsCategories.FindAsync(id);
        if (category != null)
        {
            _context.NewsCategories.Remove(category);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(NewsCategories));
    }

    // News
    public async Task<IActionResult> News()
    {
        var news = await _context.News.Include(n => n.Category).OrderByDescending(n => n.CreatedAt).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(news);
    }

    public async Task<IActionResult> CreateNews()
    {
        ViewBag.NewsCategories = await _context.NewsCategories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNews(News model)
    {
        if (ModelState.IsValid)
        {
            model.CreatedAt = DateTime.UtcNow;
            _context.News.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(News));
        }
        ViewBag.NewsCategories = await _context.NewsCategories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    public async Task<IActionResult> EditNews(int id)
    {
        var news = await _context.News.FindAsync(id);
        if (news == null) return NotFound();
        ViewBag.NewsCategories = await _context.NewsCategories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(news);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditNews(int id, News model)
    {
        if (id != model.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(News));
        }
        ViewBag.NewsCategories = await _context.NewsCategories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNews(int id)
    {
        var news = await _context.News.FindAsync(id);
        if (news != null)
        {
            _context.News.Remove(news);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(News));
    }

    // Comments
    public async Task<IActionResult> Comments()
    {
        var comments = await _context.Comments.Include(c => c.Product).OrderByDescending(c => c.CreatedAt).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(comments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveComment(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment != null)
        {
            comment.IsApproved = true;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Comments));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment != null)
        {
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Comments));
    }

    // Tickets
    public async Task<IActionResult> Tickets()
    {
        var tickets = await _context.Tickets.OrderByDescending(t => t.CreatedAt).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(tickets);
    }

    public async Task<IActionResult> TicketDetails(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();
        var replies = await _context.TicketReplies.Where(tr => tr.TicketId == id).OrderBy(tr => tr.CreatedAt).ToListAsync();
        ViewBag.Replies = replies;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReplyToTicket(int id, string message)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var reply = new TicketReply
        {
            TicketId = id,
            UserId = userId!,
            IsAdmin = true,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };
        _context.TicketReplies.Add(reply);
        ticket.Status = "Replied";
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(TicketDetails), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTicketStatus(int id, string status)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket != null)
        {
            ticket.Status = status;
            ticket.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(TicketDetails), new { id });
    }

    // Site Settings
    public async Task<IActionResult> Settings()
    {
        var settings = await _context.SiteSettings.ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSettings(List<SiteSetting> settings)
    {
        foreach (var setting in settings)
        {
            var existing = await _context.SiteSettings.FindAsync(setting.Id);
            if (existing != null)
            {
                existing.Value = setting.Value;
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Settings));
    }

    // Slider Images
    public async Task<IActionResult> Sliders()
    {
        var sliders = await _context.SliderImages.OrderBy(s => s.SortOrder).ToListAsync();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(sliders);
    }

    public async Task<IActionResult> CreateSlider()
    {
        ViewBag.Texts = await _texts.GetAllAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSlider(SliderImage model)
    {
        if (ModelState.IsValid)
        {
            _context.SliderImages.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Sliders));
        }
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    public async Task<IActionResult> EditSlider(int id)
    {
        var slider = await _context.SliderImages.FindAsync(id);
        if (slider == null) return NotFound();
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(slider);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSlider(int id, SliderImage model)
    {
        if (id != model.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Sliders));
        }
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSlider(int id)
    {
        var slider = await _context.SliderImages.FindAsync(id);
        if (slider != null)
        {
            _context.SliderImages.Remove(slider);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Sliders));
    }

    // Product Images
    public async Task<IActionResult> ManageProductImages(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();
        var images = await _context.ProductImages.Where(pi => pi.ProductId == productId).OrderBy(pi => pi.SortOrder).ToListAsync();
        ViewBag.Product = product;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(images);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProductImage(int productId, string imageUrl, bool isPrimary)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return RedirectToAction(nameof(ManageProductImages), new { productId });

        if (isPrimary)
        {
            var existingPrimary = await _context.ProductImages
                .Where(pi => pi.ProductId == productId && pi.IsPrimary)
                .ToListAsync();
            foreach (var img in existingPrimary)
                img.IsPrimary = false;
        }

        var maxOrder = await _context.ProductImages
            .Where(pi => pi.ProductId == productId)
            .MaxAsync(pi => (int?)pi.SortOrder) ?? 0;

        var image = new ProductImage
        {
            ProductId = productId,
            ImageUrl = imageUrl,
            IsPrimary = isPrimary,
            SortOrder = maxOrder + 1
        };
        _context.ProductImages.Add(image);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(ManageProductImages), new { productId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveProductImage(int id, int productId)
    {
        var image = await _context.ProductImages.FindAsync(id);
        if (image != null)
        {
            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(ManageProductImages), new { productId });
    }

    // Product Specs
    public async Task<IActionResult> ManageProductSpecs(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();
        var specs = await _context.ProductSpecs.Where(ps => ps.ProductId == productId).OrderBy(ps => ps.SortOrder).ToListAsync();
        ViewBag.Product = product;
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(specs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProductSpec(int productId, string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value))
            return RedirectToAction(nameof(ManageProductSpecs), new { productId });

        var maxOrder = await _context.ProductSpecs
            .Where(ps => ps.ProductId == productId)
            .MaxAsync(ps => (int?)ps.SortOrder) ?? 0;

        var spec = new ProductSpec
        {
            ProductId = productId,
            Key = key,
            Value = value,
            SortOrder = maxOrder + 1
        };
        _context.ProductSpecs.Add(spec);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(ManageProductSpecs), new { productId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveProductSpec(int id, int productId)
    {
        var spec = await _context.ProductSpecs.FindAsync(id);
        if (spec != null)
        {
            _context.ProductSpecs.Remove(spec);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(ManageProductSpecs), new { productId });
    }
}
