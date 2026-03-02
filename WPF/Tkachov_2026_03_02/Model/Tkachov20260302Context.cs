using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Tkachov_2026_03_02.Model;

public partial class Tkachov20260302Context : DbContext
{
    public Tkachov20260302Context()
    {
    }

    public Tkachov20260302Context(DbContextOptions<Tkachov20260302Context> options)
        : base(options)
    {
    }

    private static Tkachov20260302Context? _instance;

    public static Tkachov20260302Context GetInstance()
    {
        if (_instance == null)
        {
            _instance = new Tkachov20260302Context();
        }

        return _instance;
    }

    public virtual DbSet<AppOrder> AppOrders { get; set; }

    public virtual DbSet<AppProduct> AppProducts { get; set; }

    public virtual DbSet<AppRole> AppRoles { get; set; }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<OrderProduct> OrderProducts { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<PickupAddress> PickupAddresses { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost,1433;Database=Tkachov_2026_03_02;User ID=sa;Password=Qwe12345!;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppOrder>(entity =>
        {
            entity.ToTable("AppOrder$");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Client).WithMany(p => p.AppOrders)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppOrder$_AppUser$");

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.AppOrders)
                .HasForeignKey(d => d.OrderStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppOrder$_OrderStatus$");

            entity.HasOne(d => d.PickupPoint).WithMany(p => p.AppOrders)
                .HasForeignKey(d => d.PickupPointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppOrder$_PickupAddress$");
        });

        modelBuilder.Entity<AppProduct>(entity =>
        {
            entity.HasKey(e => e.Article);

            entity.ToTable("AppProduct$");

            entity.Property(e => e.Article).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Image).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);

            entity.HasOne(d => d.Category).WithMany(p => p.AppProducts)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppProduct$_Category$");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.AppProducts)
                .HasForeignKey(d => d.ManufacturerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppProduct$_Manufacturer$");

            entity.HasOne(d => d.Supplier).WithMany(p => p.AppProducts)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppProduct$_Supplier$");
        });

        modelBuilder.Entity<AppRole>(entity =>
        {
            entity.ToTable("AppRole$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUser$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Login).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);

            entity.HasOne(d => d.AppRole).WithMany(p => p.AppUsers)
                .HasForeignKey(d => d.AppRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUser$_AppRole$");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.ToTable("Manufacturer$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<OrderProduct>(entity =>
        {
            entity.ToTable("OrderProduct$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AppProductArticle).HasMaxLength(255);

            entity.HasOne(d => d.AppOrder).WithMany(p => p.OrderProducts)
                .HasForeignKey(d => d.AppOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderProduct$_AppOrder$");

            entity.HasOne(d => d.AppProductArticleNavigation).WithMany(p => p.OrderProducts)
                .HasForeignKey(d => d.AppProductArticle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderProduct$_AppProduct$");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.ToTable("OrderStatus$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<PickupAddress>(entity =>
        {
            entity.ToTable("PickupAddress$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(255);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Supplier$");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
