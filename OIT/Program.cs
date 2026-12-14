var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<OIT.Utils.DataRetrieval>(client =>
{
    client.BaseAddress = new Uri("https://ischool.gccis.rit.edu/api/");
    client.Timeout = TimeSpan.FromSeconds(20);
});

var app = builder.Build();
var pathBase = app.Configuration["PathBase"];
if (!string.IsNullOrEmpty(pathBase))
{
    app.UsePathBase(pathBase);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    if (!app.Environment.IsEnvironment("StaticExport"))
    {
        app.UseHsts();
    }
}
if (!app.Environment.IsEnvironment("StaticExport"))
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
