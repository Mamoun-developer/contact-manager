using ContactManager.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContactManager.Infra.Data.Configurations;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("Contacts");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).UseIdentityByDefaultColumn();

        builder.Property(c => c.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.JobTitle)
            .HasMaxLength(150);

        builder.Property(c => c.Company)
            .HasMaxLength(150);

        builder.Property(c => c.Notes)
            .HasMaxLength(2000);

        builder.Property(c => c.IsFavorite)
            .HasDefaultValue(false);

        builder.Property(c => c.CreatedAtUtc)
            .HasDefaultValueSql("NOW() AT TIME ZONE 'utc'");

        builder.Property(c => c.UpdatedAtUtc)
            .HasDefaultValueSql("NOW() AT TIME ZONE 'utc'");

        builder.HasMany(c => c.Phones)
            .WithOne(p => p.Contact)
            .HasForeignKey(p => p.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Addresses)
            .WithOne(a => a.Contact)
            .HasForeignKey(a => a.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.SocialProfiles)
            .WithOne(s => s.Contact)
            .HasForeignKey(s => s.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.ContactGroups)
            .WithOne(cg => cg.Contact)
            .HasForeignKey(cg => cg.ContactId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
