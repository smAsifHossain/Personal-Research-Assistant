using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using PersonalResearchAssistantV5.Models;

namespace PersonalResearchAssistantV5.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IDataProtectionKeyContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : this((DbContextOptions)options) { }

        protected ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<UserPdf> UserPdfs => Set<UserPdf>();
        public DbSet<PaperPage> PaperPages => Set<PaperPage>();
        public DbSet<PaperFile> PaperFiles => Set<PaperFile>();
        public DbSet<ResearchNote> ResearchNotes => Set<ResearchNote>();
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder model)
        {
            base.OnModelCreating(model);
            if (Database.ProviderName == "MySql.EntityFrameworkCore")
                model.Entity<ApplicationUser>().Property(user => user.LockoutEnd).HasColumnType("datetime(6)");
            model.Entity<UserPdf>().HasIndex(paper => new { paper.UserId, paper.Sha256 }).IsUnique();
            model.Entity<PaperPage>().HasKey(page => new { page.PaperId, page.Number });
            model.Entity<PaperPage>().HasOne(page => page.Paper).WithMany(paper => paper.Pages).HasForeignKey(page => page.PaperId);
            model.Entity<ResearchNote>().HasOne<UserPdf>().WithMany(paper => paper.Notes).HasForeignKey(note => note.PaperId);
            model.Entity<PaperFile>().HasOne<UserPdf>().WithOne().HasForeignKey<PaperFile>(file => file.PaperId);
        }
    }

    public sealed class PostgresApplicationDbContext(DbContextOptions<PostgresApplicationDbContext> options)
        : ApplicationDbContext(options);
}
