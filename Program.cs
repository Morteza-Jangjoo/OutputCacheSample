var builder = WebApplication.CreateBuilder(args);

// Add output cache service
// افزودن سرویس کش خروجی
builder.Services.AddOutputCache();

// Razor Pages and APIs
// Razor Pages و API ها
builder.Services.AddRazorPages();
builder.Services.AddControllers();

// Define conditional output cache policy
// تعریف پالیسی کش خروجی شرطی
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("TimePolicy", policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(20))
              .SetVaryByQuery("noCache");
    });
});

var app = builder.Build();

app.UseRouting();

// Enable output cache
// فعال‌سازی کش خروجی
app.UseOutputCache();

app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
    endpoints.MapControllers();
});

app.Run();