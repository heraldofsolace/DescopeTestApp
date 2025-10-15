using DescopeTestApp;
using Descope;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

var config = new DescopeConfig(
    projectId: builder.Configuration?["DescopeProjectId"]
    ?? throw new Exception("Unable to load Descope project ID."));
var descopeClient = new DescopeClient(config);

builder.Services.AddSingleton(new DescopeClient(config));

builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();


// Set LoginPath in AddCookie to ensure the handler uses /Login
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanadaOnly", policy => policy.RequireClaim("domain", "mycompany.ca"));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.UseMiddleware<AuthenticationMiddleware>();
// app.UseMiddleware<BearerAuthenticationMiddleware>();

app.Run();
