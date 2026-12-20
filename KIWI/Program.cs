using KIWI.Services;
using Microsoft.EntityFrameworkCore;
using KIWI.Filters;
using KIWI.Services;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddScoped<SessionTokenAuthorizationFilter>();
    builder.Services.AddControllersWithViews(options => options.Filters.AddService<SessionTokenAuthorizationFilter>());
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddScoped<IDbHelper, DbHelper>();
    builder.Services.AddScoped<IItemGroupService, ItemGroupService>();
    builder.Services.AddScoped<IThemeSettingsService, ThemeSettingsService>();
    builder.Services.AddScoped<ISessionTokenService, SessionTokenService>();
    builder.Services.AddScoped<ISaasManagementService, SaasManagementService>();
    builder.Services.AddScoped<IInventoryNotificationService, InventoryNotificationService>();
    //builder.Services.AddDistributedMemoryCache();
    //builder.Services.AddSession();
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(30);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });
    var app = builder.Build();

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseSession();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Account}/{action=Login}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "startup-error.txt"), ex.ToString());
    throw;
}