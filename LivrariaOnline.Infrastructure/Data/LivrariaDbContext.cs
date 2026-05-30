using LivrariaOnline.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LivrariaOnline.Infrastructure.Data;

public class LivrariaDbContext(DbContextOptions<LivrariaDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUsers(modelBuilder);
        ConfigureAuthors(modelBuilder);
        ConfigureCategories(modelBuilder);
        ConfigureBooks(modelBuilder);
        ConfigureOrders(modelBuilder);
        ConfigureOrderItems(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Id).HasColumnName("id");
            entity.Property(user => user.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(user => user.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            entity.Property(user => user.PasswordHash).HasColumnName("password_hash").HasMaxLength(300).IsRequired();
            entity.Property(user => user.Role).HasColumnName("role").HasMaxLength(40).IsRequired();
            entity.Property(user => user.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasIndex(user => user.Email).IsUnique();
        });
    }

    private static void ConfigureAuthors(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.ToTable("authors");
            entity.HasKey(author => author.Id);
            entity.Property(author => author.Id).HasColumnName("id");
            entity.Property(author => author.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(author => author.Biography).HasColumnName("biography").HasMaxLength(1000);
            entity.Property(author => author.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasIndex(author => author.Name).IsUnique();
        });
    }

    private static void ConfigureCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Id).HasColumnName("id");
            entity.Property(category => category.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            entity.Property(category => category.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(category => category.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasIndex(category => category.Name).IsUnique();
        });
    }

    private static void ConfigureBooks(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("books");
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Id).HasColumnName("id");
            entity.Property(book => book.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            entity.Property(book => book.Isbn).HasColumnName("isbn").HasMaxLength(30).IsRequired();
            entity.Property(book => book.Description).HasColumnName("description").HasMaxLength(1500);
            entity.Property(book => book.Price).HasColumnName("price").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(book => book.StockQuantity).HasColumnName("stock_quantity").IsRequired();
            entity.Property(book => book.AuthorId).HasColumnName("author_id").IsRequired();
            entity.Property(book => book.CategoryId).HasColumnName("category_id").IsRequired();
            entity.Property(book => book.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.Property(book => book.UpdatedAt).HasColumnName("updated_at");

            entity.HasIndex(book => book.Isbn).IsUnique();
            entity.HasOne<Author>().WithMany().HasForeignKey(book => book.AuthorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Category>().WithMany().HasForeignKey(book => book.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureOrders(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
            entity.HasKey(order => order.Id);
            entity.Property(order => order.Id).HasColumnName("id");
            entity.Property(order => order.UserId).HasColumnName("user_id").IsRequired();
            entity.Property(order => order.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(order => order.TotalAmount).HasColumnName("total_amount").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(order => order.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasOne<User>().WithMany().HasForeignKey(order => order.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(order => order.Items).WithOne().HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureOrderItems(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.OrderId).HasColumnName("order_id").IsRequired();
            entity.Property(item => item.BookId).HasColumnName("book_id").IsRequired();
            entity.Property(item => item.BookTitle).HasColumnName("book_title").HasMaxLength(200).IsRequired();
            entity.Property(item => item.Quantity).HasColumnName("quantity").IsRequired();
            entity.Property(item => item.UnitPrice).HasColumnName("unit_price").HasColumnType("numeric(10,2)").IsRequired();
            entity.Ignore(item => item.TotalPrice);

            entity.HasOne<Book>().WithMany().HasForeignKey(item => item.BookId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
