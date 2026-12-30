using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<WebApplication1.DAL.AppDbContext>(options =>
    options.UseOracle(connectionString));
builder.Services.AddSingleton<WebApplication1.Services.IRatingsSource, WebApplication1.Services.SampleRatingsSource>();

// הדשבורד מציג נתוני דמה עד ש-Dashboard:UseMockData יהיה false.
if (builder.Configuration.GetValue("Dashboard:UseMockData", true))
    builder.Services.AddSingleton<WebApplication1.DAL.IAcFaultsSource, WebApplication1.DAL.MockAcFaultsSource>();
else
    builder.Services.AddScoped<WebApplication1.DAL.IAcFaultsSource, WebApplication1.DAL.EfAcFaultsSource>();

// תחזית עבודה: שמירה לקובץ, ובבסיס הנתונים רק כשהטבלה TEAM3_WORK_ITEMS קיימת.
if (builder.Configuration.GetValue("Forecast:UseDatabase", false))
    builder.Services.AddScoped<WebApplication1.Services.Forecast.IWorkItemStore, WebApplication1.Services.Forecast.EfWorkItemStore>();
else
    builder.Services.AddSingleton<WebApplication1.Services.Forecast.IWorkItemStore>(new WebApplication1.Services.Forecast.FileWorkItemStore(
        Path.Combine(builder.Environment.ContentRootPath, "App_Data", "team3-work-items.json")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Entry}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
