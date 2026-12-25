using Microsoft.EntityFrameworkCore;
using LearningCRM.Infrastructure;
using LearningCRM.Infrastructure.Persistence;
using LearningCRM.Api.Infrastructure;
using Microsoft.AspNetCore.Identity;
using LearningCRM.Application.Customers.Interfaces;
using LearningCRM.Application.Customers.Services;
using LearningCRM.Application.CustomerNotes.Interfaces;
using LearningCRM.Application.CustomerNotes.Services;
using LearningCRM.Application.CustomerFollowUps.Interfaces;
using LearningCRM.Application.CustomerFollowUps.Services;
using LearningCRM.Application.Dashboard.Interfaces;
using LearningCRM.Application.Dashboard.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>();
builder.Services.AddControllers();


#region Infrastructure Registration

builder.Services.AddInfrastructure(
    builder.Configuration,
    typeof(Program).Assembly.GetName().Name!);

#endregion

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
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.AddAuthorization();

#region Customer Dependency Injection
builder.Services.AddScoped<
    ICustomerService, CustomerService>();
#endregion

#region Customer Note Dependency Injection
builder.Services.AddScoped<
    ICustomerNoteService,
    CustomerNoteService>();
#endregion

#region Customer Follow Up Dependency Injection
builder.Services.AddScoped<
    ICustomerFollowUpService,
    CustomerFollowUpService>();
#endregion

#region Dashboard Dependency Injection
builder.Services.AddSingleton<TimeProvider>(
    TimeProvider.System);

builder.Services.AddScoped<
    IDashboardService,
    DashboardService>();
#endregion


var app = builder.Build();

app.UseExceptionHandler();

app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

#region DatabaseConnectionCheck

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    try
    {
        if (await db.Database.CanConnectAsync())
        {
            app.Logger.LogInformation(
                "Database connection successful."
            );
        }
        else
        {
            app.Logger.LogWarning(
                "Database connection failed."
            );
        }
    }
    catch (Exception)
    {
        app.Logger.LogError(
            "An error occurred while connecting to the database."
        );
    }
}

#endregion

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