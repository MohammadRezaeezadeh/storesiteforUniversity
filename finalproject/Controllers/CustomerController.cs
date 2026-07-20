using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using finalproject.Data;
using finalproject.Models;
using finalproject.ViewModels;

namespace finalproject.Controllers;

[Authorize]
public class CustomerController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public CustomerController(AppDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var orderCount = await _context.Orders.CountAsync(o => o.UserId == userId);
        var ticketCount = await _context.Tickets.CountAsync(t => t.UserId == userId);
        var openTickets = await _context.Tickets.CountAsync(t => t.UserId == userId && t.Status == "Open");
        ViewBag.OrderCount = orderCount;
        ViewBag.TicketCount = ticketCount;
        ViewBag.OpenTickets = openTickets;
        return View();
    }

    public async Task<IActionResult> MyOrders()
    {
        var userId = _userManager.GetUserId(User);
        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> OrderDetails(int id)
    {
        var userId = _userManager.GetUserId(User);
        var order = await _context.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order == null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();
        var model = new ProfileViewModel
        {
            UserName = user.UserName ?? "",
            Email = user.Email ?? "",
            Phone = user.PhoneNumber,
            Address = null
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        user.Email = model.Email;
        user.PhoneNumber = model.Phone;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = "پروفایل با موفقیت بروزرسانی شد";
        return RedirectToAction(nameof(Profile));
    }

    public IActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
    {
        if (newPassword != confirmPassword)
        {
            ModelState.AddModelError("", "رمز عبور جدید با تطابق ندارد");
            return View();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (result.Succeeded)
        {
            TempData["Success"] = "رمز عبور با موفقیت تغییر کرد";
            return RedirectToAction(nameof(Profile));
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View();
    }

    public async Task<IActionResult> Tickets()
    {
        var userId = _userManager.GetUserId(User);
        var tickets = await _context.Tickets
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(tickets);
    }

    public IActionResult CreateTicket()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTicket(TicketFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var userId = _userManager.GetUserId(User);
        var ticket = new Ticket
        {
            UserId = userId!,
            Title = model.Title,
            Description = model.Description,
            Status = "Open",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        TempData["Success"] = "تیکت با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Tickets));
    }

    public async Task<IActionResult> TicketDetails(int id)
    {
        var userId = _userManager.GetUserId(User);
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (ticket == null) return NotFound();

        var replies = await _context.TicketReplies
            .Where(tr => tr.TicketId == id)
            .OrderBy(tr => tr.CreatedAt)
            .ToListAsync();
        ViewBag.Replies = replies;
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReplyToTicket(int id, string message)
    {
        var userId = _userManager.GetUserId(User);
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (ticket == null) return NotFound();

        var reply = new TicketReply
        {
            TicketId = id,
            UserId = userId!,
            IsAdmin = false,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };
        _context.TicketReplies.Add(reply);
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(TicketDetails), new { id });
    }
}
