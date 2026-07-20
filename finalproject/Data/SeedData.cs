using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using finalproject.Models;

namespace finalproject.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Create roles
        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        // Create admin user
        if (await userManager.FindByNameAsync("admin") == null)
        {
            var admin = new IdentityUser { UserName = "admin", Email = "admin@shop.com" };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed categories
        if (!context.Categories.Any())
        {
            var categories = new List<Category>
            {
                new() { Name = "الکترونیک", Description = "لوازم الکترونیکی و دیجیتال", SortOrder = 1, ImageUrl = "https://picsum.photos/seed/electronics/400/300" },
                new() { Name = "پوشاک", Description = "لباس و پوشاک مردانه و زنانه", SortOrder = 2, ImageUrl = "https://picsum.photos/seed/clothing/400/300" },
                new() { Name = "کتاب", Description = "کتاب‌های چاپی و الکترونیکی", SortOrder = 3, ImageUrl = "https://picsum.photos/seed/books/400/300" },
                new() { Name = "خانه و آشپزخانه", Description = "لوازم خانگی و آشپزخانه", SortOrder = 4, ImageUrl = "https://picsum.photos/seed/kitchen/400/300" },
                new() { Name = "ورزشی", Description = "لوازم ورزشی و تفریحی", SortOrder = 5, ImageUrl = "https://picsum.photos/seed/sports/400/300" },
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        // Update categories missing images
        var categoryImageMap = new Dictionary<string, string>
        {
            ["الکترونیک"] = "https://picsum.photos/seed/electronics/400/300",
            ["پوشاک"] = "https://picsum.photos/seed/clothing/400/300",
            ["کتاب"] = "https://picsum.photos/seed/books/400/300",
            ["خانه و آشپزخانه"] = "https://picsum.photos/seed/kitchen/400/300",
            ["ورزشی"] = "https://picsum.photos/seed/sports/400/300",
        };

        var categoriesToUpdate = await context.Categories
            .Where(c => string.IsNullOrEmpty(c.ImageUrl))
            .ToListAsync();

        foreach (var category in categoriesToUpdate)
        {
            if (categoryImageMap.TryGetValue(category.Name, out var imageUrl))
            {
                category.ImageUrl = imageUrl;
            }
        }

        if (categoriesToUpdate.Any())
            await context.SaveChangesAsync();

        // Seed products
        if (!context.Products.Any())
        {
            var products = new List<Product>
            {
                new() { Name = "گوشی هوشمند مدل X1", Description = "گوشی هوشمند با صفحه‌نمایش ۶.۵ اینچی و دوربین ۴۸ مگاپیکسلی", Price = 15990000, CategoryId = 1, Stock = 25, ImageUrl = "https://picsum.photos/seed/smartphone/400/400" },
                new() { Name = "لپ‌تاپ مدل ProBook", Description = "لپ‌تاپ ۱۴ اینچی با پردازنده نسل ۱۳ اینتل", Price = 32500000, CategoryId = 1, Stock = 10, ImageUrl = "https://picsum.photos/seed/laptop/400/400" },
                new() { Name = "هدفون بی‌سیم مدل SoundMax", Description = "هدفون بلوتوثی با نویزگیر فعال", Price = 2450000, CategoryId = 1, Stock = 40, ImageUrl = "https://picsum.photos/seed/headphone/400/400" },
                new() { Name = "کت مردانه کلاسیک", Description = "کت مردانه پارچه‌ای مناسب مجالس", Price = 3200000, CategoryId = 2, Stock = 15, ImageUrl = "https://picsum.photos/seed/jacket/400/400" },
                new() { Name = "پیراهن زنانه مجلسی", Description = "پیراهن زنانه طرح گلدار مناسب مهمانی", Price = 1850000, CategoryId = 2, Stock = 30, ImageUrl = "https://picsum.photos/seed/dress/400/400" },
                new() { Name = "کفش ورزشی مردانه", Description = "کفش ورزشی سبک مناسب دویدن", Price = 2100000, CategoryId = 2, Stock = 20, ImageUrl = "https://picsum.photos/seed/shoes/400/400" },
                new() { Name = "رمان جدید", Description = "رمان پرفروش سال ۱۴۰۳", Price = 280000, CategoryId = 3, Stock = 50, ImageUrl = "https://picsum.photos/seed/novel/400/400" },
                new() { Name = "کتاب آموزش برنامه‌نویسی", Description = "آموزش کامل C# و ASP.NET Core", Price = 350000, CategoryId = 3, Stock = 35, ImageUrl = "https://picsum.photos/seed/coding/400/400" },
                new() { Name = "ست قابلمه آشپزخانه", Description = "ست ۱۰ پارچه قابلمه استیل ضد زنگ", Price = 4500000, CategoryId = 4, Stock = 12, ImageUrl = "https://picsum.photos/seed/cookware/400/400" },
                new() { Name = "قهوه‌ساز برقی", Description = "قهوه‌ساز اتوماتیک با ظرفیت ۱۲ فنجان", Price = 3800000, CategoryId = 4, Stock = 18, ImageUrl = "https://picsum.photos/seed/coffee/400/400" },
                new() { Name = "توپ فوتبال حرفه‌ای", Description = "توپ فوتبال فیفا پرو مدل ۲۰۲۴", Price = 850000, CategoryId = 5, Stock = 45, ImageUrl = "https://picsum.photos/seed/football/400/400" },
                new() { Name = "دمبل ۱۰ کیلویی", Description = "دمبل چدنی با روکش لاستیکی (جفت)", Price = 1200000, CategoryId = 5, Stock = 30, ImageUrl = "https://picsum.photos/seed/dumbbell/400/400" },
            };
            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }

        // Update products missing images
        var imageMap = new Dictionary<string, string>
        {
            ["گوشی هوشمند مدل X1"] = "https://picsum.photos/seed/smartphone/400/400",
            ["لپ‌تاپ مدل ProBook"] = "https://picsum.photos/seed/laptop/400/400",
            ["هدفون بی‌سیم مدل SoundMax"] = "https://picsum.photos/seed/headphone/400/400",
            ["کت مردانه کلاسیک"] = "https://picsum.photos/seed/jacket/400/400",
            ["پیراهن زنانه مجلسی"] = "https://picsum.photos/seed/dress/400/400",
            ["کفش ورزشی مردانه"] = "https://picsum.photos/seed/shoes/400/400",
            ["رمان جدید"] = "https://picsum.photos/seed/novel/400/400",
            ["کتاب آموزش برنامه‌نویسی"] = "https://picsum.photos/seed/coding/400/400",
            ["ست قابلمه آشپزخانه"] = "https://picsum.photos/seed/cookware/400/400",
            ["قهوه‌ساز برقی"] = "https://picsum.photos/seed/coffee/400/400",
            ["توپ فوتبال حرفه‌ای"] = "https://picsum.photos/seed/football/400/400",
            ["دمبل ۱۰ کیلویی"] = "https://picsum.photos/seed/dumbbell/400/400",
        };

        var productsToUpdate = await context.Products
            .Where(p => string.IsNullOrEmpty(p.ImageUrl))
            .ToListAsync();

        foreach (var product in productsToUpdate)
        {
            if (imageMap.TryGetValue(product.Name, out var imageUrl))
            {
                product.ImageUrl = imageUrl;
            }
        }

        if (productsToUpdate.Any())
            await context.SaveChangesAsync();

        // Seed static texts
        if (!context.StaticTexts.Any())
        {
            var texts = new List<StaticText>
            {
                new() { Key = "site_name", Value = "فروشگاه آنلاین" },
                new() { Key = "site_tagline", Value = "بهترین محصولات با بهترین قیمت" },
                new() { Key = "nav_home", Value = "خانه" },
                new() { Key = "nav_products", Value = "محصولات" },
                new() { Key = "nav_categories", Value = "دسته‌بندی‌ها" },
                new() { Key = "nav_about", Value = "درباره ما" },
                new() { Key = "nav_contact", Value = "تماس با ما" },
                new() { Key = "nav_cart", Value = "سبد خرید" },
                new() { Key = "nav_login", Value = "ورود" },
                new() { Key = "nav_register", Value = "ثبت‌نام" },
                new() { Key = "nav_logout", Value = "خروج" },
                new() { Key = "footer_text", Value = "تمامی حقوق برای فروشگاه آنلاین محفوظ است." },
                new() { Key = "home_hero_title", Value = "فروشگاه آنلاین" },
                new() { Key = "home_hero_subtitle", Value = "محصولات با کیفیت با قیمت مناسب" },
                new() { Key = "home_featured_products", Value = "محصولات ویژه" },
                new() { Key = "home_view_all", Value = "مشاهده همه محصولات" },
                new() { Key = "products_title", Value = "همه محصولات" },
                new() { Key = "products_search", Value = "جستجو..." },
                new() { Key = "products_no_results", Value = "محصولی یافت نشد" },
                new() { Key = "product_details", Value = "مشاهده جزئیات" },
                new() { Key = "product_add_to_cart", Value = "افزودن به سبد خرید" },
                new() { Key = "product_price", Value = "قیمت" },
                new() { Key = "product_stock", Value = "موجودی" },
                new() { Key = "product_in_stock", Value = "موجود" },
                new() { Key = "product_out_of_stock", Value = "ناموجود" },
                new() { Key = "cart_title", Value = "سبد خرید" },
                new() { Key = "cart_empty", Value = "سبد خرید شما خالی است" },
                new() { Key = "cart_total", Value = "جمع کل" },
                new() { Key = "cart_checkout", Value = "تکمیل خرید" },
                new() { Key = "cart_remove", Value = "حذف" },
                new() { Key = "cart_quantity", Value = "تعداد" },
                new() { Key = "about_title", Value = "درباره ما" },
                new() { Key = "about_content", Value = "فروشگاه آنلاین با هدف ارائه بهترین محصولات با کیفیت و قیمت مناسب در سال ۱۴۰۳ تاسیس شد. ما تلاش می‌کنیم تا بهترین تجربه خرید آنلاین را برای شما فراهم کنیم." },
                new() { Key = "contact_title", Value = "تماس با ما" },
                new() { Key = "contact_email", Value = "ایمیل" },
                new() { Key = "contact_phone", Value = "تلفن" },
                new() { Key = "contact_address", Value = "آدرس" },
                new() { Key = "contact_address_value", Value = "تهران، خیابان ولیعصر، پلاک ۱۲۳" },
                new() { Key = "contact_phone_value", Value = "۰۲۱-۱۲۳۴۵۶۷۸" },
                new() { Key = "contact_email_value", Value = "info@shop.com" },
                new() { Key = "categories_title", Value = "دسته‌بندی محصولات" },
                new() { Key = "login_title", Value = "ورود به حساب" },
                new() { Key = "register_title", Value = "ایجاد حساب جدید" },
                new() { Key = "order_title", Value = "سفارش من" },
                new() { Key = "order_status", Value = "وضعیت سفارش" },
                new() { Key = "search_placeholder", Value = "نام محصول را جستجو کنید..." },
                new() { Key = "all_categories", Value = "همه دسته‌بندی‌ها" },
                new() { Key = "filter_sort", Value = "مرتب‌سازی" },
                new() { Key = "sort_newest", Value = "جدیدترین" },
                new() { Key = "sort_price_low", Value = "ارزان‌ترین" },
                new() { Key = "sort_price_high", Value = "گران‌ترین" },
                new() { Key = "breadcrumb_home", Value = "خانه" },
                new() { Key = "breadcrumb_products", Value = "محصولات" },
                new() { Key = "newsletter_title", Value = "خبرنامه" },
                new() { Key = "newsletter_text", Value = "از جدیدترین محصولات و تخفیف‌ها باخبر شوید" },
                new() { Key = "newsletter_placeholder", Value = "ایمیل خود را وارد کنید" },
                new() { Key = "newsletter_button", Value = "عضویت" },
            };
            context.StaticTexts.AddRange(texts);
            await context.SaveChangesAsync();
        }

        // Seed news categories
        if (!context.NewsCategories.Any())
        {
            var newsCategories = new List<NewsCategory>
            {
                new() { Name = "اخبار سایت", Description = "اخبار و بروزرسانی‌های فروشگاه", SortOrder = 1 },
                new() { Name = "تخفیف‌ها", Description = "تخفیف‌ها و پیشنهادات ویژه", SortOrder = 2 },
                new() { Name = "آموزشی", Description = "مقالات و محتوای آموزشی", SortOrder = 3 },
            };
            context.NewsCategories.AddRange(newsCategories);
            await context.SaveChangesAsync();
        }

        // Seed news
        if (!context.News.Any())
        {
            var news = new List<News>
            {
                new() { Title = "بازگشایی فروشگاه آنلاین", Content = "فروشگاه آنلاین با هدف ارائه بهترین محصولات با کیفیت و قیمت مناسب افتتاح شد. ما تلاش می‌کنیم تا بهترین تجربه خرید آنلاین را برای شما فراهم کنیم.", AuthorName = "مدیریت فروشگاه", NewsCategoryId = 1, IsPublished = true, ImageUrl = "https://picsum.photos/seed/news1/800/400" },
                new() { Title = "تخفیف ویژه ۳۰ درصدی محصولات الکترونیک", Content = "به مناسبت بازگشایی فروشگاه، تخفیف ویژه ۳۰ درصدی روی تمام محصولات الکترونیک اعمال شد. این فرصت را از دست ندهید.", AuthorName = "تیم فروش", NewsCategoryId = 2, IsPublished = true, ImageUrl = "https://picsum.photos/seed/news2/800/400" },
                new() { Title = "راهنمای خرید لپ‌تاپ مناسب", Content = "انتخاب لپ‌تاپ مناسب کار آسانی نیست. در این مقاله نکات مهمی را برای خرید لپ‌تاپ مناسب نیازهای شما ارائه می‌دهیم.", AuthorName = "تیم آموزش", NewsCategoryId = 3, IsPublished = true, ImageUrl = "https://picsum.photos/seed/news3/800/400" },
            };
            context.News.AddRange(news);
            await context.SaveChangesAsync();
        }

        // Seed site settings
        if (!context.SiteSettings.Any())
        {
            var settings = new List<SiteSetting>
            {
                new() { Key = "site_name", Value = "فروشگاه آنلاین", Description = "نام سایت" },
                new() { Key = "site_description", Value = "بهترین محصولات با بهترین قیمت", Description = "توضیحات سایت" },
                new() { Key = "contact_email", Value = "info@shop.com", Description = "ایمیل تماس" },
                new() { Key = "contact_phone", Value = "۰۲۱-۱۲۳۴۵۶۷۸", Description = "تلفن تماس" },
                new() { Key = "contact_address", Value = "تهران، خیابان ولیعصر، پلاک ۱۲۳", Description = "آدرس" },
                new() { Key = "footer_text", Value = "تمامی حقوق برای فروشگاه آنلاین محفوظ است.", Description = "متن فوتر" },
                new() { Key = "social_instagram", Value = "#", Description = "لینک اینستاگرام" },
                new() { Key = "social_telegram", Value = "#", Description = "لینک تلگرام" },
            };
            context.SiteSettings.AddRange(settings);
            await context.SaveChangesAsync();
        }

        // Seed slider images
        if (!context.SliderImages.Any())
        {
            var sliders = new List<SliderImage>
            {
                new() { Title = "محصولات جدید", Subtitle = "جدیدترین محصولات فروشگاه", ImageUrl = "https://picsum.photos/seed/slider1/1200/500", LinkUrl = "/Products", SortOrder = 1, IsActive = true },
                new() { Title = "تخفیف ویژه", Subtitle = "تا ۳۰ درصد تخفیف روی محصولات منتخب", ImageUrl = "https://picsum.photos/seed/slider2/1200/500", LinkUrl = "/Products", SortOrder = 2, IsActive = true },
                new() { Title = "ضمانت اصالت", Subtitle = "تمامی محصولات اصل و اورجینال", ImageUrl = "https://picsum.photos/seed/slider3/1200/500", LinkUrl = "/Home/About", SortOrder = 3, IsActive = true },
            };
            context.SliderImages.AddRange(sliders);
            await context.SaveChangesAsync();
        }
    }
}
