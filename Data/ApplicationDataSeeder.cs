using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalResearchAssistantV5.Models;

namespace PersonalResearchAssistantV5.Data;

public sealed class ApplicationDataSeeder
{
    private readonly ApplicationDbContext _dbContext;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApplicationDataSeeder> _logger;

    public ApplicationDataSeeder(
        ApplicationDbContext dbContext,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger<ApplicationDataSeeder> logger)
    {
        _dbContext = dbContext;
        _roleManager = roleManager;
        _userManager = userManager;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        try
        {
            await _dbContext.Database.MigrateAsync();

            foreach (var role in new[] { AppRoles.Admin, AppRoles.User })
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole(role));
                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not create the {role} role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                    }
                }
            }

            if (_configuration.GetValue<bool>("BootstrapAdmin:Enabled"))
            {
                await EnsureBootstrapAdminAsync();
            }
        }
        catch (Exception exception)
        {
            _logger.LogCritical(exception, "Database initialization failed for {Provider}. Check the connection and credentials.", _dbContext.Database.ProviderName);
            throw;
        }
    }

    private async Task EnsureBootstrapAdminAsync()
    {
        var email = _configuration["BootstrapAdmin:Email"];
        var password = _configuration["BootstrapAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin is enabled, but BootstrapAdmin:Email or BootstrapAdmin:Password is missing.");
        }

        var admin = await _userManager.FindByEmailAsync(email);
        if (admin is not null)
        {
            if (!await _userManager.IsInRoleAsync(admin, AppRoles.Admin))
            {
                throw new InvalidOperationException(
                    "The bootstrap email belongs to an existing non-admin account. Use a new email address for the bootstrap administrator.");
            }
            return;
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();
        admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Name = _configuration["BootstrapAdmin:Name"] ?? "Workspace administrator",
            ContactNumber = _configuration["BootstrapAdmin:ContactNumber"] ?? "Not provided",
            UserType = AppRoles.Admin
        };

        var createResult = await _userManager.CreateAsync(admin, password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not create the bootstrap admin: {string.Join(", ", createResult.Errors.Select(error => error.Description))}");
        }

        var roleResult = await _userManager.AddToRoleAsync(admin, AppRoles.Admin);
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not assign the admin role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
        }
        await transaction.CommitAsync();
    }
}
