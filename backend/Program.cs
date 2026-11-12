/*var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
*/

using LearningCRM.Api.Services;
using Microsoft.EntityFrameworkCore;
using LearningCRM.Api.Data;
using LearningCRM.Api.Infrastructure;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>();
builder.Services.AddControllers();
builder.Services.AddSingleton<CustomerStore>();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "رشته اتصال DefaultConnection تنظیم نشده است."
    );
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString)
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
    }).AddRoles<IdentityRole>()
    .AddSignInManager()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();

app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    try
    {
        await db.Database.OpenConnectionAsync();

        Console.WriteLine("success.");

        await db.Database.CloseConnectionAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine("error : fail");
        Console.WriteLine(ex.ToString());
    }
}

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    var assignments = new[]
    {
        (Role: "Admin", Email: app.Configuration["CRM_DEV_ADMIN_EMAIL"]),
        (Role: "Agent", Email: app.Configuration["CRM_DEV_AGENT_EMAIL"])
    };

    foreach (var assignment in assignments)
    {
        if (!await roleManager.RoleExistsAsync(assignment.Role))
        {
            var created = await roleManager.CreateAsync(
                new IdentityRole(assignment.Role)
            );

            if (!created.Succeeded)
            {
                throw new InvalidOperationException(
                    $"ساخت نقش {assignment.Role} ناموفق بود."
                );
            }
        }

        if (string.IsNullOrWhiteSpace(assignment.Email))
            continue;

        var user = await userManager.FindByEmailAsync(assignment.Email.Trim());

        if (user is null)
        {
            app.Logger.LogWarning(
                "حساب آزمایشی برای نقش {Role} پیدا نشد.",
                assignment.Role
            );
            continue;
        }

        if (!await userManager.IsInRoleAsync(user, assignment.Role))
        {
            var assigned = await userManager.AddToRoleAsync(
                user, assignment.Role
            );

            if (!assigned.Succeeded)
            {
                throw new InvalidOperationException(
                    $"اختصاص نقش {assignment.Role} ناموفق بود."
                );
            }
        }
    }
}
app.MapControllers();

app.Run();