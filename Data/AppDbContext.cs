using System;
using System.Collections.Generic;
using Map_interr.Models;
using Microsoft.EntityFrameworkCore;

namespace Map_interr.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<Kategory> Kategories { get; set; }

    public virtual DbSet<Map> Maps { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<__EFMigrationsHistory> __EFMigrationsHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb3_general_ci")
            .HasCharSet("utf8mb3");

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.id_event).HasName("PRIMARY");

            entity.ToTable("Event");

            entity.HasIndex(e => e.Kategory_id_kategory, "fk_Event_Kategory1_idx");

            entity.HasIndex(e => e.Map_id_map, "fk_Event_Map_idx");

            entity.Property(e => e.citate).HasMaxLength(99);
            entity.Property(e => e.place).HasMaxLength(45);

            entity.HasOne(d => d.Kategory_id_kategoryNavigation).WithMany(p => p.Events)
                .HasForeignKey(d => d.Kategory_id_kategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Event_Kategory1");

            entity.HasOne(d => d.Map_id_mapNavigation).WithMany(p => p.Events)
                .HasForeignKey(d => d.Map_id_map)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Event_Map");
        });

        modelBuilder.Entity<Kategory>(entity =>
        {
            entity.HasKey(e => e.id_kategory).HasName("PRIMARY");

            entity.ToTable("Kategory");

            entity.Property(e => e.name_kategory).HasMaxLength(45);
        });

        modelBuilder.Entity<Map>(entity =>
        {
            entity.HasKey(e => e.id_map).HasName("PRIMARY");

            entity.ToTable("Map");

            entity.Property(e => e.name_map).HasMaxLength(45);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.id_user).HasName("PRIMARY");

            entity.ToTable("User");

            entity.Property(e => e.login_user).HasMaxLength(45);
            entity.Property(e => e.mail_user).HasMaxLength(45);
            entity.Property(e => e.password_user).HasMaxLength(45);
        });

        modelBuilder.Entity<__EFMigrationsHistory>(entity =>
        {
            entity.HasKey(e => e.MigrationId).HasName("PRIMARY");

            entity
                .ToTable("__EFMigrationsHistory")
                .HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.MigrationId).HasMaxLength(150);
            entity.Property(e => e.ProductVersion).HasMaxLength(32);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
