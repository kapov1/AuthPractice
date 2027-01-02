using Auth.Domain.Entities;
using Auth.Domain.Validations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", "public", t =>
        {
            t.HasCheckConstraint(
                "ck_username_min_length",
                $"length(username) >= {UserValidation.MinUsernameLength}");

            t.HasCheckConstraint(
                "ck_email_min_length",
                $"length(email) >= {UserValidation.MinEmailLength}");

            t.HasCheckConstraint(
                "ck_password_hash_not_empty", 
                "length(password_hash) > 0");

            t.HasCheckConstraint(
                "ck_description_min_length",
                $"length(description) >= {UserValidation.MinDescriptionLength}");

            t.HasCheckConstraint(
                "ck_age_range",
                $"age <= {UserValidation.MaxAge} and age >= {UserValidation.MinAge}");
        });

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.Property(u => u.Username)
            .HasColumnName("username")
            .HasMaxLength(UserValidation.MaxUsernameLength)
            .IsRequired();

        builder.Property(u => u.PasswordHash)
            .HasColumnName("password_hash")
            .IsRequired();

        builder.PrimitiveCollection(u => u.Roles)
            .HasColumnName("roles")
            .HasColumnType("text[]")
            .IsRequired();

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(UserValidation.MaxEmailLength)
            .IsRequired();

        builder.Property(u => u.Name)
            .HasColumnName("name")
            .HasMaxLength(UserValidation.MaxNameLength)
            .IsRequired();

        builder.Property(u => u.Description)
            .HasColumnName("description")
            .HasMaxLength(UserValidation.MaxDescriptionLength);

        builder.Property(u => u.Age)
            .HasColumnName("age")
            .IsRequired();

        builder.Property(u => u.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .ValueGeneratedOnAdd();

        builder.HasIndex(u => u.Username)
            .IsUnique()
            .HasDatabaseName("ix_username");

        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("ix_email");

        builder.HasIndex(u => u.Roles)
            .HasMethod("gin")
            .HasDatabaseName("ix_roles");
    }
}
