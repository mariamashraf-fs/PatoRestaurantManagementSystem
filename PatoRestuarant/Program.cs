using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Repositories.AdminTableRepositories;
using PatoRestuarant.Repositories.BlogRepository;
using PatoRestuarant.Repositories.CategoryRepository;
using PatoRestuarant.Repositories.EventRepositories;
using PatoRestuarant.Repositories.HomeRepositories;
using PatoRestuarant.Repositories.MenuRepositories;
using PatoRestuarant.Repositories.MessageRepositories;
using PatoRestuarant.Repositories.ProfileRepository;
using PatoRestuarant.Repositories.ReservationRepositories;
using PatoRestuarant.Repositories.ReviewRepositories;
using PatoRestuarant.Repositories.StaffRepositories;
using PatoRestuarant.Repositories.UserRepositories;
using PatoRestuarant.Services.AdminTableServices;
using PatoRestuarant.Services.BlogServices;
using PatoRestuarant.Services.CategoryServices;
using PatoRestuarant.Services.EvantServices;
using PatoRestuarant.Services.HomeServices;
using PatoRestuarant.Services.MenuServices;
using PatoRestuarant.Services.MessageServices;
using PatoRestuarant.Services.ProfileService;
using PatoRestuarant.Services.ReservationServices;
using PatoRestuarant.Services.ReviewServices;
using PatoRestuarant.Services.StaffServices;
using PatoRestuarant.Services.UserServices;

namespace PatoRestuarant
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<PatoDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("MyConnectionString"),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    )
                )
            );

           
            builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
            })
            .AddEntityFrameworkStores<PatoDbContext>()
            .AddDefaultTokenProviders()
            .AddRoles<IdentityRole<int>>();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
            });

            // Repositories & Services Registrations...
            builder.Services.AddScoped<IMenuRepository, MenuRepository>();
            builder.Services.AddScoped<IMenuService, MenuService>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IMessageRepository, MessageRepository>();
            builder.Services.AddScoped<IMessageService, MessageService>();
            builder.Services.AddScoped<IHomeRepository, HomeRepository>();
            builder.Services.AddScoped<IHomeService, HomeService>();
            builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
            builder.Services.AddScoped<IReservationService, ReservationService>();
            builder.Services.AddScoped<ITableRepository, TableRepository>();
            builder.Services.AddScoped<ITableService, TableService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IBlogRepository, BlogRepository>();
            builder.Services.AddScoped<IBlogService, BlogService>();
            builder.Services.AddScoped<IStaffRepository, StaffRepository>();
            builder.Services.AddScoped<IStaffService, StaffService>();
            builder.Services.AddScoped<IEventRepository, EventRepository>();
            builder.Services.AddScoped<IEventService, EventService>();
            builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
            builder.Services.AddScoped<IProfileService, ProfileService>();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

           
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
                    var userManager = services.GetRequiredService<UserManager<User>>();

                    if (!await roleManager.RoleExistsAsync("Admin"))
                        await roleManager.CreateAsync(new IdentityRole<int>("Admin"));

                    if (!await roleManager.RoleExistsAsync("Customer"))
                        await roleManager.CreateAsync(new IdentityRole<int>("Customer"));

                    var adminEmail = "admin@pato.com";
                    var adminUser = await userManager.FindByEmailAsync(adminEmail);
                    if (adminUser == null)
                    {
                        var newAdmin = new User
                        {
                            UserName = adminEmail,
                            Email = adminEmail,
                            FullName = "System Admin",
                            PhoneNumber = "01000000000",
                            Role = "Admin"
                        };

                        var createAdmin = await userManager.CreateAsync(newAdmin, "Admin@123");
                        if (createAdmin.Succeeded)
                        {
                            await userManager.AddToRoleAsync(newAdmin, "Admin");
                        }
                    }
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding roles/admin.");
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}