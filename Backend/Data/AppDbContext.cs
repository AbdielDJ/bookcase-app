using BackEnd.Modules.Auth.Entities;
using BackEnd.Modules.Authors.Entities;
using BackEnd.Modules.Books.Entities;
using Microsoft.EntityFrameworkCore;

namespace BackEnd.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuración de usuarios
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Name)
                  .IsRequired().HasMaxLength(100);

            entity.Property(u => u.Email)
                  .IsRequired().HasMaxLength(200);

            entity.Property(u => u.PasswordHash)
                  .IsRequired();

            entity.HasIndex(u => u.Email).IsUnique();
        });

        // Configuración de autores
        modelBuilder.Entity<Author>(entity =>
        {
            entity.Property(a => a.Name)
                  .IsRequired().HasMaxLength(100);

            entity.Property(a => a.Biography)
                  .HasMaxLength(2000).IsRequired(false);

            entity.Property(a => a.Nationality)
                  .HasMaxLength(100).IsRequired(false);

            entity.Property(a => a.PhotoUrl)
                  .HasMaxLength(2048).IsRequired(false);
        });

        // Configuración de libros
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title)
                  .IsRequired().HasMaxLength(150);

            entity.Property(b => b.Genre)
                  .HasMaxLength(100).IsRequired(false);

            entity.Property(b => b.Synopsis)
                  .HasMaxLength(3000).IsRequired(false);

            entity.Property(b => b.PublicationYear)
                  .IsRequired(false);

            entity.Property(b => b.PageCount)
                  .IsRequired(false);

            entity.Property(b => b.CoverUrl)
                  .HasMaxLength(2048).IsRequired(false);

            entity.HasOne(b => b.Author)
                  .WithMany(a => a.Books)
                  .HasForeignKey(b => b.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}