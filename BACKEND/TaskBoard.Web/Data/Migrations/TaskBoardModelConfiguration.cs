using Microsoft.EntityFrameworkCore;

namespace TaskBoard.Web.Migrations;

internal static class TaskBoardModelConfiguration
{
    public static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.29");

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRole", entity =>
        {
            entity.Property<string>("Id").HasColumnType("TEXT");
            entity.Property<string>("ConcurrencyStamp")
                .IsConcurrencyToken()
                .HasColumnType("TEXT");
            entity.Property<string>("Name")
                .HasMaxLength(256)
                .HasColumnType("TEXT");
            entity.Property<string>("NormalizedName")
                .HasMaxLength(256)
                .HasColumnType("TEXT");
            entity.HasKey("Id");
            entity.HasIndex("NormalizedName")
                .IsUnique()
                .HasDatabaseName("RoleNameIndex")
                .HasFilter("[NormalizedName] IS NOT NULL");
            entity.ToTable("AspNetRoles", (string)null);
        });

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>",
            entity =>
            {
                entity.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");
                entity.Property<string>("ClaimType").HasColumnType("TEXT");
                entity.Property<string>("ClaimValue").HasColumnType("TEXT");
                entity.Property<string>("RoleId")
                    .IsRequired()
                    .HasColumnType("TEXT");
                entity.HasKey("Id");
                entity.HasIndex("RoleId");
                entity.ToTable("AspNetRoleClaims", (string)null);
            });

        modelBuilder.Entity("TaskBoard.Web.Models.ApplicationUser", entity =>
        {
            entity.Property<string>("Id").HasColumnType("TEXT");
            entity.Property<int>("AccessFailedCount").HasColumnType("INTEGER");
            entity.Property<string>("ConcurrencyStamp")
                .IsConcurrencyToken()
                .HasColumnType("TEXT");
            entity.Property<DateTime>("CreatedAt")
                .ValueGeneratedOnAdd()
                .HasColumnType("TEXT")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property<string>("Email")
                .HasMaxLength(256)
                .HasColumnType("TEXT");
            entity.Property<bool>("EmailConfirmed").HasColumnType("INTEGER");
            entity.Property<bool>("LockoutEnabled").HasColumnType("INTEGER");
            entity.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("TEXT");
            entity.Property<string>("NormalizedEmail")
                .HasMaxLength(256)
                .HasColumnType("TEXT");
            entity.Property<string>("NormalizedUserName")
                .HasMaxLength(256)
                .HasColumnType("TEXT");
            entity.Property<string>("PasswordHash").HasColumnType("TEXT");
            entity.Property<string>("PhoneNumber").HasColumnType("TEXT");
            entity.Property<bool>("PhoneNumberConfirmed").HasColumnType("INTEGER");
            entity.Property<string>("SecurityStamp").HasColumnType("TEXT");
            entity.Property<bool>("TwoFactorEnabled").HasColumnType("INTEGER");
            entity.Property<string>("UserName")
                .HasMaxLength(256)
                .HasColumnType("TEXT");
            entity.HasKey("Id");
            entity.HasIndex("NormalizedEmail").HasDatabaseName("EmailIndex");
            entity.HasIndex("NormalizedUserName")
                .IsUnique()
                .HasDatabaseName("UserNameIndex")
                .HasFilter("[NormalizedUserName] IS NOT NULL");
            entity.ToTable("AspNetUsers", (string)null);
        });

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserClaim<string>",
            entity =>
            {
                entity.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");
                entity.Property<string>("ClaimType").HasColumnType("TEXT");
                entity.Property<string>("ClaimValue").HasColumnType("TEXT");
                entity.Property<string>("UserId")
                    .IsRequired()
                    .HasColumnType("TEXT");
                entity.HasKey("Id");
                entity.HasIndex("UserId");
                entity.ToTable("AspNetUserClaims", (string)null);
            });

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserLogin<string>",
            entity =>
            {
                entity.Property<string>("LoginProvider")
                    .HasMaxLength(128)
                    .HasColumnType("TEXT");
                entity.Property<string>("ProviderKey")
                    .HasMaxLength(128)
                    .HasColumnType("TEXT");
                entity.Property<string>("ProviderDisplayName").HasColumnType("TEXT");
                entity.Property<string>("UserId")
                    .IsRequired()
                    .HasColumnType("TEXT");
                entity.HasKey("LoginProvider", "ProviderKey");
                entity.HasIndex("UserId");
                entity.ToTable("AspNetUserLogins", (string)null);
            });

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserRole<string>",
            entity =>
            {
                entity.Property<string>("UserId").HasColumnType("TEXT");
                entity.Property<string>("RoleId").HasColumnType("TEXT");
                entity.HasKey("UserId", "RoleId");
                entity.HasIndex("RoleId");
                entity.ToTable("AspNetUserRoles", (string)null);
            });

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserToken<string>",
            entity =>
            {
                entity.Property<string>("UserId").HasColumnType("TEXT");
                entity.Property<string>("LoginProvider")
                    .HasMaxLength(128)
                    .HasColumnType("TEXT");
                entity.Property<string>("Name")
                    .HasMaxLength(128)
                    .HasColumnType("TEXT");
                entity.Property<string>("Value").HasColumnType("TEXT");
                entity.HasKey("UserId", "LoginProvider", "Name");
                entity.ToTable("AspNetUserTokens", (string)null);
            });

        modelBuilder.Entity("TaskBoard.Web.Models.TaskItem", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");
            entity.Property<DateTime>("CreatedAt")
                .ValueGeneratedOnAdd()
                .HasColumnType("TEXT")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property<string>("Description")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasMaxLength(500)
                .HasColumnType("TEXT")
                .HasDefaultValue("");
            entity.Property<DateTime?>("DueDate").HasColumnType("TEXT");
            entity.Property<string>("Priority")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasMaxLength(20)
                .HasColumnType("TEXT")
                .HasDefaultValue("Orta");
            entity.Property<string>("Status")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasMaxLength(30)
                .HasColumnType("TEXT")
                .HasDefaultValue("Açık");
            entity.Property<string>("Title")
                .IsRequired()
                .HasMaxLength(80)
                .HasColumnType("TEXT");
            entity.Property<int>("Version")
                .ValueGeneratedOnAdd()
                .IsConcurrencyToken()
                .HasColumnType("INTEGER")
                .HasDefaultValue(1);
            entity.HasKey("Id");
            entity.ToTable("TaskItems", (string)null);
        });

        AddIdentityRelationships(modelBuilder);
    }

    private static void AddIdentityRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>",
            entity => entity
                .HasOne("Microsoft.AspNetCore.Identity.IdentityRole", null)
                .WithMany()
                .HasForeignKey("RoleId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired());

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserClaim<string>",
            entity => entity
                .HasOne("TaskBoard.Web.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired());

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserLogin<string>",
            entity => entity
                .HasOne("TaskBoard.Web.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired());

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserRole<string>",
            entity =>
            {
                entity.HasOne("Microsoft.AspNetCore.Identity.IdentityRole", null)
                    .WithMany()
                    .HasForeignKey("RoleId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
                entity.HasOne("TaskBoard.Web.Models.ApplicationUser", null)
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

        modelBuilder.Entity(
            "Microsoft.AspNetCore.Identity.IdentityUserToken<string>",
            entity => entity
                .HasOne("TaskBoard.Web.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired());
    }
}
