using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ZD3.ModelsDB;

public partial class DishesContext : DbContext
{
    public DishesContext()
    {
    }

    public DishesContext(DbContextOptions<DishesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Name> Names { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Provider> Providers { get; set; }

    public virtual DbSet<Pv> Pvs { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Type> Types { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server = localhost\\SQLEXPRESS; Database = Dishes; Integrated Security = True; Encrypt = false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.IdManufacturer);

            entity.ToTable("Manufacturer");

            entity.Property(e => e.IdManufacturer).ValueGeneratedNever();
        });

        modelBuilder.Entity<Name>(entity =>
        {
            entity.HasKey(e => e.Idname);

            entity.ToTable("Name");

            entity.Property(e => e.Idname)
                .ValueGeneratedNever()
                .HasColumnName("IDName");
            entity.Property(e => e.Name1).HasColumnName("Name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Idorder);

            entity.ToTable("Order");

            entity.Property(e => e.Idorder)
                .ValueGeneratedNever()
                .HasColumnName("IDOrder");
            entity.Property(e => e.Fio).HasColumnName("FIO");
            entity.Property(e => e.Idpv).HasColumnName("IDPV");
            entity.Property(e => e.Idstatus).HasColumnName("IDStatus");

            entity.HasOne(d => d.IdpvNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Idpv)
                .HasConstraintName("FK_Order_PV");

            entity.HasOne(d => d.IdstatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Idstatus)
                .HasConstraintName("FK_Order_Status");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Idproduct);

            entity.ToTable("Product");

            entity.Property(e => e.Idproduct)
                .ValueGeneratedNever()
                .HasColumnName("IDProduct");
            entity.Property(e => e.Article).HasMaxLength(6);
            entity.Property(e => e.Idmanufacturer).HasColumnName("IDManufacturer");
            entity.Property(e => e.Idname).HasColumnName("IDName");
            entity.Property(e => e.Idprovider).HasColumnName("IDProvider");
            entity.Property(e => e.Idtype).HasColumnName("IDType");

            entity.HasOne(d => d.IdmanufacturerNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Idmanufacturer)
                .HasConstraintName("FK_Product_Manufacturer");

            entity.HasOne(d => d.IdnameNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Idname)
                .HasConstraintName("FK_Product_Name");

            entity.HasOne(d => d.IdproviderNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Idprovider)
                .HasConstraintName("FK_Product_Provider");

            entity.HasOne(d => d.IdtypeNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Idtype)
                .HasConstraintName("FK_Product_Type");
        });

        modelBuilder.Entity<Provider>(entity =>
        {
            entity.HasKey(e => e.Idprovider);

            entity.ToTable("Provider");

            entity.Property(e => e.Idprovider)
                .ValueGeneratedNever()
                .HasColumnName("IDProvider");
        });

        modelBuilder.Entity<Pv>(entity =>
        {
            entity.HasKey(e => e.Idpv);

            entity.ToTable("PV");

            entity.Property(e => e.Idpv)
                .ValueGeneratedNever()
                .HasColumnName("IDPV");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Idrole);

            entity.ToTable("Role");

            entity.Property(e => e.Idrole)
                .ValueGeneratedNever()
                .HasColumnName("IDRole");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Idstatus);

            entity.ToTable("Status");

            entity.Property(e => e.Idstatus)
                .ValueGeneratedNever()
                .HasColumnName("IDStatus");
            entity.Property(e => e.Status1).HasColumnName("Status");
        });

        modelBuilder.Entity<Type>(entity =>
        {
            entity.HasKey(e => e.Idtype);

            entity.ToTable("Type");

            entity.Property(e => e.Idtype)
                .ValueGeneratedNever()
                .HasColumnName("IDType");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_Data_User");

            entity.ToTable("User");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.Fio).HasColumnName("FIO");
            entity.Property(e => e.Idrole).HasColumnName("IDRole");

            entity.HasOne(d => d.IdroleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Idrole)
                .HasConstraintName("FK_Data_User_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
