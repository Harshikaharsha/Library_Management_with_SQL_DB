using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace bookmanager.Models;

public partial class BookmanagerContext : DbContext
{
    public BookmanagerContext()
    {
    }

    public BookmanagerContext(DbContextOptions<BookmanagerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Borrowing> Borrowings { get; set; }

    public virtual DbSet<Publication> Publications { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=bookmanager;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.HasKey(e => e.BorrowingId).HasName("PK__Borrowin__6CD933F7FC0C9586");

            entity.Property(e => e.BorrowingId).HasColumnName("BorrowingID");
            entity.Property(e => e.BorrowedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.IsbnNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ISBN_Number");
            entity.Property(e => e.ReturnDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.IsbnNumberNavigation).WithMany(p => p.Borrowings)
                .HasForeignKey(d => d.IsbnNumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Borrowings_Publications");

            entity.HasOne(d => d.User).WithMany(p => p.Borrowings)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Borrowings_Users");
        });

        modelBuilder.Entity<Publication>(entity =>
        {
            entity.HasKey(e => e.IsbnNumber).HasName("PK__publicat__FB28D4836207D780");

            entity.ToTable("publications");

            entity.Property(e => e.IsbnNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ISBN_Number");
            entity.Property(e => e.Author)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACE8812589");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E40440BB5C").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534E3EDA8EE").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
