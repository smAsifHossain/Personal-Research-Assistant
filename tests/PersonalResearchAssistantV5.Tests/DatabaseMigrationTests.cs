using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PersonalResearchAssistantV5.Data;

namespace PersonalResearchAssistantV5.Tests;

public sealed class DatabaseMigrationTests
{
    [Fact]
    public void Migrations_generate_a_complete_mysql_schema_without_connecting()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySQL("server=localhost;database=research_atlas_test;user=test;password=test")
            .Options;

        using var context = new ApplicationDbContext(options);
        var migrator = context.GetService<IMigrator>();

        var script = migrator.GenerateScript();

        Assert.Contains("AspNetUsers", script, StringComparison.Ordinal);
        Assert.Contains("UserPdfs", script, StringComparison.Ordinal);
        Assert.Contains("AUTO_INCREMENT", script, StringComparison.OrdinalIgnoreCase);
    }
}
