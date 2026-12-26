using System.Net;
using System.Text.RegularExpressions;
using M_ID_Blog.DataAccess.Concrete.EntityFramework;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace M_ID_Blog.Tests;

/// <summary>
/// End-to-end tests against a real PostgreSQL database.
/// Set BLOG_TEST_DB to a connection string; the database is dropped and recreated.
/// </summary>
public sealed class BlogFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.local";
    public const string Password = "Deneme-1234";

    public BlogFactory()
    {
        var connection = Environment.GetEnvironmentVariable("BLOG_TEST_DB")
            ?? "Host=localhost;Database=midblog_test;Username=postgres;Password=postgres";
        if (!connection.Contains("test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("BLOG_TEST_DB must point to a test database.");

        using (var context = new MidBlogContext(new DbContextOptionsBuilder<MidBlogContext>().UseNpgsql(connection).Options))
            context.Database.EnsureDeleted();

        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", connection);
        Environment.SetEnvironmentVariable("SeedAdmin__Email", AdminEmail);
        Environment.SetEnvironmentVariable("SeedAdmin__Password", Password);
        Environment.SetEnvironmentVariable("SeedDemoData", "true");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Testing");

    public Browser Open() => new(CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }));
}

public sealed class Browser(HttpClient client)
{
    public async Task<string> Get(string url, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(expected, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }

    public Task<string> Post(string formPage, string url, params (string Key, string Value)[] fields) =>
        PostContent(formPage, url, token => new FormUrlEncodedContent(
            fields.Select(f => KeyValuePair.Create(f.Key, f.Value)).Append(KeyValuePair.Create("__RequestVerificationToken", token))));

    public async Task<string> PostContent(string formPage, string url, Func<string, HttpContent> body, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var token = Regex.Match(await Get(formPage), "__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        var response = await client.PostAsync(url, body(token));
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.True(response.StatusCode == expected, $"{url}: {(int)response.StatusCode}\n{html}");
        return html;
    }

    public Task<string> Login(string email) =>
        Post("/Account/Login", "/Account/Login", ("Email", email), ("Password", BlogFactory.Password));

    public Task<string> Register(string name, string email) =>
        Post("/Account/Register", "/Account/Register", ("FullName", name), ("Email", email),
            ("Password", BlogFactory.Password), ("ConfirmPassword", BlogFactory.Password));

    /// <summary>Creates a post and returns the address of its page.</summary>
    public async Task<string> Write(string title)
    {
        var categoryId = Regex.Match(await Get("/Post/Create"), "<option value=\"([1-9]\\d*)\"").Groups[1].Value;
        await Post("/Post/Create", "/Post/Create", ("Title", title), ("Content", "Deneme içeriği"), ("CategoryId", categoryId));
        return Regex.Match(await Get("/Post/MyPosts"), $"href=\"(/Post/Details/\\d+)\">{Regex.Escape(title)}<").Groups[1].Value;
    }
}

public class BlogTests(BlogFactory factory) : IClassFixture<BlogFactory>
{
    private static string NewEmail() => $"{Guid.NewGuid():N}@test.local";

    [Fact]
    public async Task Home_page_lists_posts_and_filters_them()
    {
        var visitor = factory.Open();
        Assert.Contains("Katmanlı mimariye neden geçtim?", await visitor.Get("/"));

        var results = await visitor.Get("/Home/Search?query=reflog");
        Assert.Contains("Bugün öğrendiğim üç küçük şey", results);
        Assert.DoesNotContain("Katmanlı mimariye", results);
    }

    [Fact]
    public async Task Members_can_write_comment_reply_and_like()
    {
        var author = factory.Open();
        await author.Register("Ayşe Yazar", NewEmail());
        var post = await author.Write("Ayşe'nin yazısı");
        var postId = post.Split('/').Last();

        var reader = factory.Open();
        await reader.Register("Ali Okur", NewEmail());
        var page = await reader.Post(post, "/Comment/Add", ("PostId", postId), ("Content", "Eline sağlık"));
        Assert.Contains("Eline sağlık", page);
        var commentId = Regex.Match(page, "id=\"yorum-(\\d+)\"").Groups[1].Value;

        page = await author.Post(post, "/Comment/Reply", ("PostId", postId), ("ParentCommentId", commentId), ("Content", "Teşekkürler Ali"));
        Assert.Contains("Teşekkürler Ali", page);
        Assert.Contains("Ayşe Yazar", page);

        page = await author.Post(post, "/Comment/Like", ("id", commentId), ("postId", postId));
        Assert.Contains("Beğeniyi geri al (1)", page);
        page = await author.Post(post, "/Comment/Unlike", ("id", commentId), ("postId", postId));
        Assert.DoesNotContain("Beğeniyi geri al", page);

        page = await reader.Post(post, "/Comment/Edit", ("Id", commentId), ("Content", "Çok yararlı"));
        Assert.Contains("Çok yararlı", page);
        Assert.Contains("Ali Okur", page);
    }

    [Fact]
    public async Task Only_the_owner_or_an_admin_can_change_a_post()
    {
        var owner = factory.Open();
        await owner.Register("Sahibi", NewEmail());
        var post = await owner.Write("Korunan yazı");
        var editPage = post.Replace("Details", "Edit");

        var stranger = factory.Open();
        await stranger.Register("Yabancı", NewEmail());
        Assert.Contains("yetkiniz yok", await stranger.Get(editPage));

        var admin = factory.Open();
        await admin.Login(BlogFactory.AdminEmail);
        var categoryId = Regex.Match(await admin.Get(editPage), "<option value=\"([1-9]\\d*)\"").Groups[1].Value;
        var page = await admin.Post(editPage, "/Post/Edit", ("Id", post.Split('/').Last()), ("Title", "Düzenlenen yazı"),
            ("Content", "Yeni içerik"), ("CategoryId", categoryId), ("KeepExistingImage", "true"), ("KeepExistingVideo", "true"));
        Assert.Contains("Düzenlenen yazı", page);
        // The author stays the same after an admin edit.
        Assert.Contains("Düzenlenen yazı", await owner.Get("/Post/MyPosts"));
    }

    [Theory]
    [InlineData("foto.png", true)]
    [InlineData("sayfa.html", false)]
    public async Task Only_media_files_are_accepted(string fileName, bool accepted)
    {
        var member = factory.Open();
        await member.Register("Yükleyen", NewEmail());
        var categoryId = Regex.Match(await member.Get("/Post/Create"), "<option value=\"([1-9]\\d*)\"").Groups[1].Value;

        var page = await member.PostContent("/Post/Create", "/Post/Create", token => new MultipartFormDataContent
        {
            { new StringContent("Görselli yazı"), "Title" },
            { new StringContent("İçerik"), "Content" },
            { new StringContent(categoryId), "CategoryId" },
            { new StringContent(token), "__RequestVerificationToken" },
            { new ByteArrayContent(new byte[] { 1, 2, 3 }), "Image", fileName }
        });

        Assert.Equal(accepted, page.Contains("/uploads/posts/"));
        Assert.Equal(!accepted, page.Contains("Yalnızca şu dosya türleri"));
    }

    [Fact]
    public async Task Admin_can_manage_categories_and_users()
    {
        var email = NewEmail();
        var member = factory.Open();
        await member.Register("Kapatılacak Üye", email);
        Assert.Contains("yetkiniz yok", await member.Get("/Admin/Dashboard"));

        var admin = factory.Open();
        await admin.Login(BlogFactory.AdminEmail);
        Assert.Contains("Son yazılar", await admin.Get("/Admin/Dashboard"));

        var name = "Gezi " + Guid.NewGuid().ToString("N")[..6];
        Assert.Contains(name, await admin.Post("/Admin/Category/Create", "/Admin/Category/Create", ("Name", name), ("Description", "Yol notları")));

        var users = await admin.Get("/Admin/User");
        var editUrl = Regex.Match(users[users.IndexOf(email, StringComparison.Ordinal)..], "/Admin/User/Edit/([\\w-]+)");
        await admin.Post(editUrl.Value, "/Admin/User/Edit", ("Id", editUrl.Groups[1].Value), ("FullName", "Kapatılacak Üye"),
            ("IsActive", "false"), ("SelectedRoles", "User"));
        Assert.Contains("Bu hesap kapatılmış", await factory.Open().Login(email));
    }

    [Fact]
    public async Task Wrong_password_and_missing_pages_are_explained()
    {
        var visitor = factory.Open();
        Assert.Contains("parola hatalı", await visitor.Post("/Account/Login", "/Account/Login",
            ("Email", BlogFactory.AdminEmail), ("Password", "yanlis-parola-1")));
        Assert.Contains("Sayfa bulunamadı", await visitor.Get("/Post/Details/999999", HttpStatusCode.NotFound));
    }
}
