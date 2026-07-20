using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using finalproject.Data;
using finalproject.Models;
using finalproject.Services;
using finalproject.ViewModels;

namespace finalproject.Controllers;

public class CartController : Controller
{
    private readonly AppDbContext _context;
    private readonly StaticTextService _texts;
    private readonly UserManager<IdentityUser> _userManager;

    private const string CartSessionKey = "Cart";

    public CartController(AppDbContext context, StaticTextService texts, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _texts = texts;
        _userManager = userManager;
    }

    private List<CartItem> GetCart()
    {
        var cartJson = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(cartJson))
            return new List<CartItem>();

        return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }

    public async Task<IActionResult> Index()
    {
        var cart = GetCart();
        var viewModel = new CartViewModel { Items = cart };
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null || !product.IsActive)
            return NotFound();

        var cart = GetCart();
        var existing = cart.FirstOrDefault(c => c.ProductId == productId);

        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImage = product.ImageUrl,
                Price = product.Price,
                Quantity = quantity
            });
        }

        SaveCart(cart);

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return Json(new { success = true, totalItems = cart.Sum(i => i.Quantity) });

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(c => c.ProductId == productId);
        SaveCart(cart);

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return Json(new { success = true, totalItems = cart.Sum(i => i.Quantity) });

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);

        if (item != null)
        {
            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;

            SaveCart(cart);
        }

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return Json(new { success = true, totalItems = cart.Sum(i => i.Quantity) });

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Clear()
    {
        HttpContext.Session.Remove(CartSessionKey);
        return RedirectToAction("Index");
    }

    [Authorize]
    public async Task<IActionResult> Checkout()
    {
        var cart = GetCart();
        if (!cart.Any())
            return RedirectToAction("Index");

        var viewModel = new CheckoutViewModel { Items = cart };
        ViewBag.Texts = await _texts.GetAllAsync();
        return View(viewModel);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = GetCart();
        if (!cart.Any())
            return RedirectToAction("Index");

        model.Items = cart;

        if (!ModelState.IsValid)
        {
            ViewBag.Texts = await _texts.GetAllAsync();
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Index", "Account");

        var order = new Order
        {
            UserId = user.Id,
            Address = model.Address,
            Phone = model.Phone,
            TotalAmount = model.Total,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in cart)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null || !product.IsActive || product.Stock < item.Quantity)
            {
                TempData["Error"] = $"محصول {item.ProductName} موجودی کافی ندارد";
                return RedirectToAction("Index");
            }

            product.Stock -= item.Quantity;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price
            });
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        HttpContext.Session.Remove(CartSessionKey);

        return RedirectToAction("OrderConfirmation", new { id = order.Id });
    }

    [Authorize]
    public async Task<IActionResult> OrderConfirmation(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Index", "Account");

        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

        if (order == null) return NotFound();

        var viewModel = new OrderConfirmationViewModel
        {
            OrderId = order.Id,
            TotalAmount = order.TotalAmount,
            Address = order.Address ?? "",
            Phone = order.Phone ?? "",
            CreatedAt = order.CreatedAt,
            Items = order.OrderItems.Select(oi => new OrderItemViewModel
            {
                ProductName = oi.Product.Name,
                ProductImage = oi.Product.ImageUrl,
                Quantity = oi.Quantity,
                Price = oi.Price
            }).ToList()
        };

        ViewBag.Texts = await _texts.GetAllAsync();
        return View(viewModel);
    }
}
