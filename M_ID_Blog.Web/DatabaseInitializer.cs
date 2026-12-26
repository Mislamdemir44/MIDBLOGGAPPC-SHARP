using M_ID_Blog.DataAccess.Concrete.EntityFramework;
using M_ID_Blog.Entities.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace M_ID_Blog.Web
{
    /// <summary>Creates the database, the roles, the first admin and (optionally) sample content.</summary>
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<MidBlogContext>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // The schema is created from the model until a first migration is added
            if (context.Database.GetMigrations().Any())
                await context.Database.MigrateAsync();
            else
                await context.Database.EnsureCreatedAsync();

            foreach (var role in new[] { "Admin", "Manager", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Skipped unless SeedAdmin:Email and SeedAdmin:Password are configured
            var email = app.Configuration["SeedAdmin:Email"];
            var password = app.Configuration["SeedAdmin:Password"];
            AppUser? admin = null;
            if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
            {
                admin = await userManager.FindByEmailAsync(email);
                if (admin == null)
                {
                    admin = new AppUser { UserName = email, Email = email, FullName = "Yönetici", EmailConfirmed = true };
                    var result = await userManager.CreateAsync(admin, password);
                    if (!result.Succeeded)
                        throw new InvalidOperationException("Yönetici oluşturulamadı: " + string.Join(" ", result.Errors.Select(e => e.Description)));

                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { Name = "Yazılım", Description = "Kod, mimari ve araçlar" },
                    new Category { Name = "Yapay Zeka", Description = "Modeller ve uygulamalar" },
                    new Category { Name = "Günlük", Description = "Kısa notlar" });
                await context.SaveChangesAsync();
            }

            if (admin != null && app.Configuration.GetValue<bool>("SeedDemoData") && !await context.Posts.AnyAsync())
                await AddDemoPostsAsync(context, admin);
        }

        private static async Task AddDemoPostsAsync(MidBlogContext context, AppUser author)
        {
            var categories = await context.Categories.ToDictionaryAsync(c => c.Name);
            var now = DateTime.UtcNow;
            context.Posts.AddRange(
                new Post
                {
                    Title = "Katmanlı mimariye neden geçtim?",
                    Content = "İlk projelerimde veritabanı sorgularını doğrudan controller içine yazıyordum.\n\nProje büyüdükçe aynı sorguyu üç yerde düzeltmem gerekti. Sorguları repository sınıflarına, kuralları servislere taşıyınca değişiklik tek dosyaya indi.",
                    UserId = author.Id, Category = categories["Yazılım"], CreatedDate = now.AddDays(-1), ViewCount = 42
                },
                new Post
                {
                    Title = "Yerel dil modelleriyle ilk hafta",
                    Content = "Bir hafta boyunca küçük bir dil modelini kendi bilgisayarımda çalıştırdım.\n\nKısa sorularda yeterli, uzun metinlerde ise özet istemek daha iyi sonuç veriyor.",
                    UserId = author.Id, Category = categories["Yapay Zeka"], CreatedDate = now.AddDays(-3), ViewCount = 27
                },
                new Post
                {
                    Title = "Bugün öğrendiğim üç küçük şey",
                    Content = "Git'te silinmiş bir dalı reflog ile geri getirmek, PostgreSQL'de EXPLAIN okumak ve kahveyi klavyeden uzak tutmak.",
                    UserId = author.Id, Category = categories["Günlük"], CreatedDate = now.AddDays(-6), ViewCount = 13
                });
            await context.SaveChangesAsync();
        }
    }
}
