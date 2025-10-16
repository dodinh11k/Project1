using WebApplication2.Data;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Pages.Repos;
using WebApplication2.Pages.BusinessService;
using WebApplication2.Hubs;
 
var builder = WebApplication.CreateBuilder(args);
 
// Đăng ký DI cho Repo và Service
builder.Services.AddScoped<IPlantRepository, PlantRepository>();
builder.Services.AddScoped<IPlantService, PlantService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddSignalR();
builder.Services.AddSignalR(o => o.EnableDetailedErrors = true);
 
// Đăng ký Razor Pages
builder.Services.AddRazorPages();
builder.Services.AddSession();
builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.LoginPath = "/Auth/Login";
    });
builder.Services.AddAuthorization();
 
 
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(_ => true);
    });
});
 
 
 
 
 
// Đăng ký DbContext dùng PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
 
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
 
app.UseHttpsRedirection();
app.UseStaticFiles();
 
app.UseRouting();
 
app.UseCors("CorsPolicy");         // Nếu có CORS, thì đặt trước Auth
 
app.UseSession();                 // Đặt TRƯỚC Authentication
app.UseAuthentication();           // Đặt TRƯỚC Authorization
app.UseAuthorization();
 
app.MapRazorPages();
app.MapHub<ChatHub>("/chatHub");
app.MapHub<WebApplication2.Hubs.NotificationHub>("/notificationHub");
 
// API toggle like review
app.MapPost("/api/reviews/{reviewId:int}/like", async (int reviewId, HttpContext http, IReviewService reviewService) =>
{
    var userIdStr = http.User?.FindFirst("UserId")?.Value;
    if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
    {
        return Results.Unauthorized();
    }
    var liked = await reviewService.ToggleLikeAsync(reviewId, userId);
    var count = await reviewService.CountLikesAsync(reviewId);
    return Results.Ok(new { liked, count });
}).RequireAuthorization();



app.Run();