using ContactManager.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContactManager.Infra.Data.Configurations;

public class ContactGroupConfiguration : IEntityTypeConfiguration<ContactGroup>
{
    public void Configure(EntityTypeBuilder<ContactGroup> builder)
    {
        builder.ToTable("ContactGroups");

        builder.HasKey(cg => new { cg.ContactId, cg.GroupId });

        builder.Property(cg => cg.AssignedAtUtc)
            .HasDefaultValueSql("NOW() AT TIME ZONE 'utc'");
    }
}
