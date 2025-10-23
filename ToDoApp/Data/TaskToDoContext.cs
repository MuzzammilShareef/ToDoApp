using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Models.Entities;
using ToDoApp.Services;

namespace ToDoApp.Data;

public partial class TaskToDoContext : DbContext
{
    
    public TaskToDoContext(DbContextOptions<TaskToDoContext> options) : base(options){}

    public virtual DbSet<ListTbl> ListTbls { get; set; }

    public virtual DbSet<TaskTbl> TaskTbls { get; set; }

    public DbSet<UserAccount> UsersAccounts { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Role> Roles { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ListTbl>(entity =>
        {
            entity.HasKey(e => e.ListId);

            entity.ToTable("ListTBL");

            entity.Property(e => e.ListId).HasColumnName("ListID");
            entity.Property(e => e.ListCreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ListName).HasMaxLength(100);
        });

        modelBuilder.Entity<TaskTbl>(entity =>
        {
            entity.HasKey(e => e.TaskId);

            entity.ToTable("TaskTBL");

            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.ListId).HasColumnName("ListID");
            entity.Property(e => e.TaskCreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TaskName).HasMaxLength(100);

            entity.HasOne(d => d.List).WithMany(p => p.TaskTbls).HasForeignKey(d => d.ListId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserAccount>()
           .HasIndex(u => u.UserName)
           .IsUnique();

        modelBuilder.Entity<UserRole>()
        .HasKey(ur => new { ur.UserAccountId, ur.RoleId });

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.UserAccount)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserAccountId);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);
        base.OnModelCreating(modelBuilder);

        //_ = modelBuilder.Entity<UserAccount>().HasData([
        //    new UserAccount
        //    {
        //        Id = 1,
        //        FullName = "Administratior",
        //        UserName = "admin",
        //        Password = PasswordHashHandler.HashPassword("admin123")
        //    }
        //    ]);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
