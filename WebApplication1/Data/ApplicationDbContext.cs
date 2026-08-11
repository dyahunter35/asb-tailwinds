using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Standing> Standings => Set<Standing>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Article>(entity =>
        {
            entity.HasIndex(a => a.Slug).IsUnique();
            entity.HasIndex(a => a.PublishDate);

            entity.HasOne(a => a.Category)
                .WithMany(c => c.Articles)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Author)
                .WithMany()
                .HasForeignKey(a => a.AuthorId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(a => a.Comments)
                .WithOne(c => c.Article)
                .HasForeignKey(c => c.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Comment>(entity =>
        {
            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Category>()
            .HasIndex(c => c.Slug)
            .IsUnique();

        builder.Entity<Category>()
            .HasData(
                new Category { Id = 1, Name = "الفريق الأول", Slug = "first-team", SortOrder = 1 },
                new Category { Id = 2, Name = "أخبار عاجلة", Slug = "breaking", SortOrder = 2 },
                new Category { Id = 3, Name = "الانتقالات", Slug = "transfers", SortOrder = 3 },
                new Category { Id = 4, Name = "الناشئين", Slug = "youth", SortOrder = 4 },
                new Category { Id = 5, Name = "المنتخبات", Slug = "national-teams", SortOrder = 5 },
                new Category { Id = 6, Name = "تقارير وتحليلات", Slug = "analysis", SortOrder = 6 }
            );

        builder.Entity<Team>(entity =>
        {
            entity.HasIndex(t => t.Slug).IsUnique();

            entity.HasMany(t => t.HomeMatches)
                .WithOne(m => m.HomeTeam)
                .HasForeignKey(m => m.HomeTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(t => t.AwayMatches)
                .WithOne(m => m.AwayTeam)
                .HasForeignKey(m => m.AwayTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(t => t.Players)
                .WithOne(p => p.Team)
                .HasForeignKey(p => p.TeamId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Standing>(entity =>
        {
            entity.HasIndex(s => new { s.TeamId, s.Season }).IsUnique();

            entity.HasOne(s => s.Team)
                .WithMany(t => t.Standings)
                .HasForeignKey(s => s.TeamId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Player>(entity =>
        {
            entity.HasIndex(p => new { p.TeamId, p.Number });
        });
    }
}
