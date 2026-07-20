using Microsoft.EntityFrameworkCore;
using finalproject.Data;

namespace finalproject.Services;

public class StaticTextService
{
    private readonly AppDbContext _context;
    private readonly ILogger<StaticTextService> _logger;

    public StaticTextService(AppDbContext context, ILogger<StaticTextService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<string> GetAsync(string key, string lang = "fa", string fallback = "")
    {
        var text = await _context.StaticTexts
            .FirstOrDefaultAsync(t => t.Key == key && t.Language == lang);

        return text?.Value ?? fallback;
    }

    public async Task<string> GetAsync(string key, string fallback = "")
    {
        var text = await _context.StaticTexts
            .FirstOrDefaultAsync(t => t.Key == key && t.Language == "fa");

        return text?.Value ?? fallback;
    }

    public async Task<Dictionary<string, string>> GetAllAsync(string lang = "fa")
    {
        return await _context.StaticTexts
            .Where(t => t.Language == lang)
            .ToDictionaryAsync(t => t.Key, t => t.Value);
    }

    public async Task UpdateAsync(string key, string value, string lang = "fa")
    {
        var text = await _context.StaticTexts
            .FirstOrDefaultAsync(t => t.Key == key && t.Language == lang);

        if (text != null)
        {
            text.Value = value;
        }
        else
        {
            _context.StaticTexts.Add(new Models.StaticText
            {
                Key = key,
                Value = value,
                Language = lang
            });
        }

        await _context.SaveChangesAsync();
    }
}
