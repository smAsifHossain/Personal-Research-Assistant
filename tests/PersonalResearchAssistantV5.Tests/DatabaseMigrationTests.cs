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
        Assert.Contains("PaperPages", script, StringComparison.Ordinal);
        Assert.Contains("ResearchNotes", script, StringComparison.Ordinal);
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public void PostgreSql_migrations_keep_papers_pages_notes_and_keys_off_the_filesystem()
    {
        var options = new DbContextOptionsBuilder<PostgresApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=atlas_test;Username=atlas")
            .Options;
        using var context = new PostgresApplicationDbContext(options);
        var script = context.GetService<IMigrator>().GenerateScript();

        Assert.Contains("bytea", script, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("PaperPages", script, StringComparison.Ordinal);
        Assert.Contains("ResearchNotes", script, StringComparison.Ordinal);
        Assert.Contains("DataProtectionKeys", script, StringComparison.Ordinal);
        Assert.DoesNotContain("AUTO_INCREMENT", script, StringComparison.OrdinalIgnoreCase);
        Assert.False(context.Database.HasPendingModelChanges());
    }
}
