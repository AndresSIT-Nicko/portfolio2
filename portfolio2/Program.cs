using Portfolio.Data;
using Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<Db>();
builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<ProjectRepository>();
builder.Services.AddScoped<ProjectImageRepository>();
builder.Services.AddScoped<ProjectService>();

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", o => o.LoginPath = "/Account/Login");

var app = builder.Build();

app.UseExceptionHandler("/Home/Error");                              // friendly page for anything unexpected
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");    // 404 page

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();