using ProjectApplication.Integration.Manager;
using ProjectApplication.webapi.Services;

namespace ProjectApplication.webapi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ============================
            // Configure Session
            // ============================
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // ============================
            // Register HttpClient for Reqres API
            // ============================
            builder.Services.AddHttpClient<IReqresApiManager, ReqresApiManager>();
            builder.Services.AddHttpClient<ISupplyItemService, SupplyItemService>(); // NEW: SupplyItem with HttpClient

            // ============================
            // Register Services
            // ============================
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IResourceService, ResourceService>();
            // Note: SupplyItemService is registered above with AddHttpClient

            // ============================
            // Add MVC
            // ============================
            builder.Services.AddControllersWithViews();

            // ============================
            // Swagger
            // ============================
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "Medical Supply API", Version = "v1" });
            });

            var app = builder.Build();

            // ============================
            // Pipeline
            // ============================
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Enable Swagger
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Medical Supply API v1");
                });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.MapGet("/", context =>
            {
                context.Response.Redirect("/Account/Login");
                return Task.CompletedTask;
            });

            app.Run();
        }
    }
}