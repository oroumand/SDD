using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using SimpleBlog.Data;
using SimpleBlog.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options => options.SingleLine = true);

var keysDirectory = Directory.CreateDirectory(
    Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys"));
builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(keysDirectory)
    .SetApplicationName("SimpleBlog");

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Admin/Login";
        options.Cookie.Name = "SimpleBlog.Admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.Configure<BlogStoreOptions>(
    builder.Configuration.GetSection(BlogStoreOptions.SectionName));
builder.Services.AddSingleton<IPostRepository, JsonPostRepository>();
builder.Services.AddSingleton<AdminCredentialValidator>();

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin");
    options.Conventions.AllowAnonymousToPage("/Admin/Login");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.MapGet("/health", () => Results.Text("Healthy")).AllowAnonymous();

await app.RunAsync();

public partial class Program;
