using Microsoft.EntityFrameworkCore;
using SignalRChat.Data;
using SignalRChat.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();

builder.Services.AddDbContext<ChatDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ChatDbContext>();
    context.Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllers();
app.MapHub<ChatHub>("/chatHub");

app.MapGet("/", () => Results.Redirect("/index.html"));

app.Run();
