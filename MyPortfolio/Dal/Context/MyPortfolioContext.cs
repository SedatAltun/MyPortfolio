using Microsoft.EntityFrameworkCore;
using MyPortfolio.Models;

namespace MyPortfolio.Dal.Context;

public class MyPortfolioContext : DbContext
{
    public MyPortfolioContext(DbContextOptions<MyPortfolioContext> options) : base(options)
    {
    }

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
            .HasMany(x => x.Projects)
            .WithOne(x => x.Category)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Profile>().HasData(new Profile
        {
            ProfileId = 1,
            FullName = "Sedat Altun",
            Title = "Kişisel Portfolyo",
            HeroSubtitle = "Sınırların ötesinde bir dijital evren.",
            AboutDescription = "Uzay temalı bu portfolyo, tasarım anlayışımın bir yansımasıdır. Karmaşadan uzak, sade ve işlevsel.",
            AboutSchool = "Merhaba! Ben dijital İstanbul Nişantaşı Üniversitesinde Uçak Bakım Onarım okuyorum.",
            AboutImageText = "BEN",
            Email = "sedatal0244@gmail.com",
            InstagramUrl = "https://instagram.com/sedat_altun__",
            LinkedInUrl = "https://linkedin.com/in/sedatal",
            Location = "İstanbul, Türkiye",
            FooterText = "© 2026 AkademiQ Projesi"
        });

        modelBuilder.Entity<AdminUser>().HasData(new AdminUser
        {
            AdminUserId = 1,
            UserName = "admin",
            Password = "123456",
            FullName = "Sedat Altun"
        });

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, Name = "Web Tasarım", Slug = "web", IsActive = true },
            new Category { CategoryId = 2, Name = "Yazılım", Slug = "software", IsActive = true },
            new Category { CategoryId = 3, Name = "Mobil", Slug = "mobile", IsActive = true }
        );

        modelBuilder.Entity<Skill>().HasData(
            new Skill { SkillId = 1, Name = "HTML", DisplayOrder = 1, IsActive = true },
            new Skill { SkillId = 2, Name = "CSS", DisplayOrder = 2, IsActive = true },
            new Skill { SkillId = 3, Name = "JavaScript", DisplayOrder = 3, IsActive = true },
            new Skill { SkillId = 4, Name = "React", DisplayOrder = 4, IsActive = true },
            new Skill { SkillId = 5, Name = "Node.js", DisplayOrder = 5, IsActive = true },
            new Skill { SkillId = 6, Name = "Figma", DisplayOrder = 6, IsActive = true }
        );

        modelBuilder.Entity<Project>().HasData(
            new Project { ProjectId = 1, Title = "E-Ticaret Sitesi", Description = "Online satış platformu arayüzü.", CardLabel = "WEB", CategoryId = 1, IsActive = true },
            new Project { ProjectId = 2, Title = "Stok Takip Sistemi", Description = "C# ile geliştirilmiş otomasyon.", CardLabel = "SOFT", CategoryId = 2, IsActive = true },
            new Project { ProjectId = 3, Title = "Fitness Uygulaması", Description = "Mobil uygulama arayüzü.", CardLabel = "APP", CategoryId = 3, IsActive = true }
        );
    }
}
