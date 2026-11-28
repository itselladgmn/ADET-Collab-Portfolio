using ADETPairPortfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC + dependency injection
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IMicaellaPortfolioService, MicaellaPortfolioService>();
builder.Services.AddSingleton<IRhiannePortfolioService, RhiannePortfolioService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
