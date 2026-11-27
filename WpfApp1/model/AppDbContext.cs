using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1.model;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrdersProduct> OrdersProducts { get; set; }

    public virtual DbSet<PickupPoint> PickupPoints { get; set; }

    public virtual DbSet<Producer> Producers { get; set; }

    public virtual DbSet<ProducersSupplier> ProducersSuppliers { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Street> Streets { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<UnitsMeasurement> UnitsMeasurements { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<ViewOrder> ViewOrders { get; set; }

    public virtual DbSet<ViewProduct> ViewProducts { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost; Database=practicaUP; Username=postgres; Password=12345s12345");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Categories_pkey");

            entity.HasIndex(e => e.Name, "Categories_Name_key").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Cities_pkey");

            entity.HasIndex(e => e.Name, "Cities_Name_key").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Orders_pkey");

            entity.Property(e => e.DateDelivery).HasColumnName("Date_delivery");
            entity.Property(e => e.DateOrder).HasColumnName("Date_order");
            entity.Property(e => e.IdPickupPoint).HasColumnName("Id_pickup_point");
            entity.Property(e => e.IdStatus).HasColumnName("Id_status");
            entity.Property(e => e.IdUser).HasColumnName("Id_user");

            entity.HasOne(d => d.IdPickupPointNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdPickupPoint)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Orders_Id_pickup_point_fkey");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Orders_Id_status_fkey");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Orders_Id_user_fkey");
        });

        modelBuilder.Entity<OrdersProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Orders_products_pkey");

            entity.ToTable("Orders_products");

            entity.Property(e => e.Amount).HasPrecision(10, 2);
            entity.Property(e => e.ArticleProduct)
                .HasMaxLength(20)
                .HasColumnName("Article_product");
            entity.Property(e => e.IdOrder).HasColumnName("Id_order");
            entity.Property(e => e.Price).HasPrecision(10, 2);

            entity.HasOne(d => d.ArticleProductNavigation).WithMany(p => p.OrdersProducts)
                .HasForeignKey(d => d.ArticleProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Orders_products_Article_product_fkey");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.OrdersProducts)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("Orders_products_Id_order_fkey");
        });

        modelBuilder.Entity<PickupPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Pickup_point_pkey");

            entity.ToTable("Pickup_point");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IdStreet).HasColumnName("Id_street");
            entity.Property(e => e.NumberHome).HasColumnName("Number_home");
            entity.Property(e => e.PostalCode).HasColumnName("Postal_code");

            entity.HasOne(d => d.IdStreetNavigation).WithMany(p => p.PickupPoints)
                .HasForeignKey(d => d.IdStreet)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Pickup_point_Id_street_fkey");
        });

        modelBuilder.Entity<Producer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Producers_pkey");

            entity.HasIndex(e => e.Name, "Producers_Name_key").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<ProducersSupplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Producers_Suppliers_pkey");

            entity.ToTable("Producers_Suppliers");

            entity.Property(e => e.ArticleProduct)
                .HasMaxLength(20)
                .HasColumnName("Article_product");
            entity.Property(e => e.IdSupplier).HasColumnName("Id_supplier");

            entity.HasOne(d => d.ArticleProductNavigation).WithMany(p => p.ProducersSuppliers)
                .HasForeignKey(d => d.ArticleProduct)
                .HasConstraintName("Producers_Suppliers_Article_product_fkey");

            entity.HasOne(d => d.IdSupplierNavigation).WithMany(p => p.ProducersSuppliers)
                .HasForeignKey(d => d.IdSupplier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Producers_Suppliers_Id_supplier_fkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Article).HasName("Products_pkey");

            entity.Property(e => e.Article).HasMaxLength(20);
            entity.Property(e => e.Discount).HasDefaultValue(0);
            entity.Property(e => e.IdCategory).HasColumnName("Id_category");
            entity.Property(e => e.IdProducer).HasColumnName("Id_producer");
            entity.Property(e => e.IdUnit).HasColumnName("Id_unit");
            entity.Property(e => e.Image).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(300);
            entity.Property(e => e.Price).HasPrecision(10, 2);

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Products_Id_category_fkey");

            entity.HasOne(d => d.IdProducerNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdProducer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Products_Id_producer_fkey");

            entity.HasOne(d => d.IdUnitNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdUnit)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Products_Id_unit_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Roles_pkey");

            entity.HasIndex(e => e.Name, "Roles_Name_key").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Status_pkey");

            entity.ToTable("Status");

            entity.HasIndex(e => e.Name, "Status_Name_key").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Street>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Streets_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IdCity).HasColumnName("Id_city");
            entity.Property(e => e.Name).HasMaxLength(150);

            entity.HasOne(d => d.IdCityNavigation).WithMany(p => p.Streets)
                .HasForeignKey(d => d.IdCity)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Streets_Id_city_fkey");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Suppliers_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Patronymic).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);
        });

        modelBuilder.Entity<UnitsMeasurement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Units_measurement_pkey");

            entity.ToTable("Units_measurement");

            entity.HasIndex(e => e.Name, "Units_measurement_Name_key").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(30);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Users_pkey");

            entity.HasIndex(e => e.Login, "Users_Login_key").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IdRole).HasColumnName("Id_role");
            entity.Property(e => e.Login).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Patronymic).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Users_Id_role_fkey");
        });

        modelBuilder.Entity<ViewOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_orders");

            entity.Property(e => e.DateDelivery).HasColumnName("Date_delivery");
            entity.Property(e => e.DateOrder).HasColumnName("Date_order");
            entity.Property(e => e.IdPickupPoint).HasColumnName("Id_pickup_point");
            entity.Property(e => e.IdStatus).HasColumnName("Id_status");
            entity.Property(e => e.IdUser).HasColumnName("Id_user");
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<ViewProduct>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_products");

            entity.Property(e => e.Article).HasMaxLength(20);
            entity.Property(e => e.Category).HasMaxLength(150);
            entity.Property(e => e.Image).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(300);
            entity.Property(e => e.Price).HasPrecision(10, 2);
            entity.Property(e => e.Producer).HasMaxLength(150);
            entity.Property(e => e.Unit).HasMaxLength(30);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Warehouse_pkey");

            entity.ToTable("Warehouse");

            entity.HasIndex(e => e.ArticleProduct, "Warehouse_Article_product_key").IsUnique();

            entity.Property(e => e.ArticleProduct)
                .HasMaxLength(20)
                .HasColumnName("Article_product");
            entity.Property(e => e.Quantity).HasDefaultValue(0);

            entity.HasOne(d => d.ArticleProductNavigation).WithOne(p => p.Warehouse)
                .HasForeignKey<Warehouse>(d => d.ArticleProduct)
                .HasConstraintName("Warehouse_Article_product_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
