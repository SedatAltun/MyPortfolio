using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPortfolio.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminUsers",
                columns: table => new
                {
                    AdminUserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminUsers", x => x.AdminUserId);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    MessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MessageContent = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.MessageId);
                });

            migrationBuilder.CreateTable(
                name: "Profiles",
                columns: table => new
                {
                    ProfileId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    HeroSubtitle = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AboutDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    AboutSchool = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AboutImageText = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    InstagramUrl = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LinkedInUrl = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FooterText = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profiles", x => x.ProfileId);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    SkillId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.SkillId);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CardLabel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ProjectUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ProjectId);
                    table.ForeignKey(
                        name: "FK_Projects_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AdminUsers",
                columns: new[] { "AdminUserId", "FullName", "Password", "UserName" },
                values: new object[] { 1, "Sedat Altun", "123456", "admin" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "IsActive", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, true, "Web Tasarım", "web" },
                    { 2, true, "Yazılım", "software" },
                    { 3, true, "Mobil", "mobile" }
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "ProfileId", "AboutDescription", "AboutImageText", "AboutSchool", "Email", "FooterText", "FullName", "HeroSubtitle", "InstagramUrl", "LinkedInUrl", "Location", "Title" },
                values: new object[] { 1, "Uzay temalı bu portfolyo, tasarım anlayışımın bir yansımasıdır. Karmaşadan uzak, sade ve işlevsel.", "BEN", "Merhaba! Ben dijital İstanbul Nişantaşı Üniversitesinde Uçak Bakım Onarım okuyorum.", "sedatal0244@gmail.com", "© 2026 AkademiQ Projesi", "Sedat Altun", "Sınırların ötesinde bir dijital evren.", "https://instagram.com/sedat_altun__", "https://linkedin.com/in/sedatal", "İstanbul, Türkiye", "Kişisel Portfolyo" });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "SkillId", "DisplayOrder", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 1, true, "HTML" },
                    { 2, 2, true, "CSS" },
                    { 3, 3, true, "JavaScript" },
                    { 4, 4, true, "React" },
                    { 5, 5, true, "Node.js" },
                    { 6, 6, true, "Figma" }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "CardLabel", "CategoryId", "Description", "ImageUrl", "IsActive", "ProjectUrl", "Title" },
                values: new object[] { 1, "WEB", 1, "Online satış platformu arayüzü.", "", true, "", "E-Ticaret Sitesi" });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "CardLabel", "CategoryId", "Description", "ImageUrl", "IsActive", "ProjectUrl", "Title" },
                values: new object[] { 2, "SOFT", 2, "C# ile geliştirilmiş otomasyon.", "", true, "", "Stok Takip Sistemi" });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "CardLabel", "CategoryId", "Description", "ImageUrl", "IsActive", "ProjectUrl", "Title" },
                values: new object[] { 3, "APP", 3, "Mobil uygulama arayüzü.", "", true, "", "Fitness Uygulaması" });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CategoryId",
                table: "Projects",
                column: "CategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminUsers");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Profiles");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
