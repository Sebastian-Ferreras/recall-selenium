using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recall.Domain.Entities;

namespace Recall.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        // SQLite compara en binario por defecto: NOCASE hace unico el usuario sin distinguir mayusculas
        builder.Property(u => u.UserName)
            .IsRequired()
            .HasMaxLength(50)
            .UseCollation("NOCASE");
        builder.HasIndex(u => u.UserName).IsUnique();

        builder.Property(u => u.PasswordHash).IsRequired();
    }
}
