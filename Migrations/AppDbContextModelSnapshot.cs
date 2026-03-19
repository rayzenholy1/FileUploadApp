using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using FileUploadApp.Data;

#nullable disable

namespace FileUploadApp.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("FileUploadApp.Models.Product", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<decimal>("Price").HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.ToTable("Products");
            b.HasData(
                new { Id = 1, Name = "Laptop Pro 15", Price = 1299.99m },
                new { Id = 2, Name = "Wireless Mouse", Price = 29.99m },
                new { Id = 3, Name = "USB-C Hub", Price = 49.99m });
        });

        modelBuilder.Entity("FileUploadApp.Models.ProductPhoto", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("ProductId").HasColumnType("int");
            b.Property<string>("FileName").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("StoredFileName").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("ContentType").HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.Property<long>("FileSize").HasColumnType("bigint");
            b.Property<bool>("IsMain").HasColumnType("bit");
            b.Property<int>("SortOrder").HasColumnType("int");
            b.Property<DateTime>("UploadedAt").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("ProductId", "IsMain");
            b.ToTable("ProductPhotos");
        });

        modelBuilder.Entity("FileUploadApp.Models.Order", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("CustomerName").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<string>("CustomerEmail").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<string>("ShippingAddress").HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<int>("Status").HasColumnType("int");
            b.Property<decimal>("TotalAmount").HasColumnType("decimal(18,2)");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<DateTime?>("UpdatedAt").HasColumnType("datetime2");
            b.HasKey("Id");
            b.ToTable("Orders");
        });

        modelBuilder.Entity("FileUploadApp.Models.OrderItem", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("OrderId").HasColumnType("int");
            b.Property<int>("ProductId").HasColumnType("int");
            b.Property<int>("Quantity").HasColumnType("int");
            b.Property<decimal>("UnitPrice").HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.HasIndex("OrderId");
            b.HasIndex("ProductId");
            b.ToTable("OrderItems");
        });

        modelBuilder.Entity("FileUploadApp.Models.ProductPhoto", b =>
        {
            b.HasOne("FileUploadApp.Models.Product", "Product")
                .WithMany("Photos")
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Product");
        });

        modelBuilder.Entity("FileUploadApp.Models.OrderItem", b =>
        {
            b.HasOne("FileUploadApp.Models.Order", "Order")
                .WithMany("Items")
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.HasOne("FileUploadApp.Models.Product", "Product")
                .WithMany("OrderItems")
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            b.Navigation("Order");
            b.Navigation("Product");
        });

        modelBuilder.Entity("FileUploadApp.Models.Product", b =>
        {
            b.Navigation("Photos");
            b.Navigation("OrderItems");
        });

        modelBuilder.Entity("FileUploadApp.Models.Order", b =>
        {
            b.Navigation("Items");
        });
#pragma warning restore 612, 618
    }
}
