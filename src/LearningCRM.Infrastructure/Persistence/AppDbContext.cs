using LearningCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace LearningCRM.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .Property(customer => customer.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        modelBuilder.Entity<Customer>()
            .HasIndex(customer => customer.PhoneNumber)
            .IsUnique();

        modelBuilder.Entity<CustomerNote>()
        .Property(note => note.Text)
        .HasMaxLength(2000)
        .IsRequired();

        modelBuilder.Entity<CustomerNote>()
            .HasOne<Customer>()
            .WithMany()
            .HasForeignKey(note => note.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CustomerFollowUp>()
    .Property(followUp => followUp.Title)
    .HasMaxLength(200)
    .IsRequired();

        modelBuilder.Entity<CustomerFollowUp>()
            .Property(followUp => followUp.Description)
            .HasMaxLength(2000);

        modelBuilder.Entity<CustomerFollowUp>()
            .HasOne<Customer>()
            .WithMany()
            .HasForeignKey(followUp => followUp.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public DbSet<CustomerNote> CustomerNotes { get; set; }

    public DbSet<CustomerFollowUp> CustomerFollowUps { get; set; }

}