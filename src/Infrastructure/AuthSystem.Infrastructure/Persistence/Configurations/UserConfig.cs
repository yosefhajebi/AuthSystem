using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AuthSystem.Domain.Entities;

public class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Username).IsRequired().HasMaxLength(100);
        builder.OwnsOne(u => u.Email);
        builder.OwnsOne(u => u.PasswordHash);
        builder.HasMany(u => u.Roles).WithOne().OnDelete(DeleteBehavior.Cascade);
    }
}
