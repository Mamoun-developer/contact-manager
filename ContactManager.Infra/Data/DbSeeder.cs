using ContactManager.Core.Entities;
using ContactManager.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infra.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Groups.AnyAsync() || await context.Contacts.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var family = new Group { Name = "Family", Description = "Family members and relatives", ColorHex = "#10B981" };
        var work = new Group { Name = "Work", Description = "Colleagues and business contacts", ColorHex = "#3B82F6" };
        var friends = new Group { Name = "Friends", Description = "Close friends and social circle", ColorHex = "#F59E0B" };
        var vip = new Group { Name = "VIP", Description = "Priority and key contacts", ColorHex = "#8B5CF6" };

        await context.Groups.AddRangeAsync(family, work, friends, vip);
        await context.SaveChangesAsync();

        var contacts = new List<Contact>
        {
            new()
            {
                FirstName = "Alice", LastName = "Johnson", JobTitle = "Engineering Manager", Company = "Acme Corp",
                Notes = "Met at annual tech summit.", IsFavorite = true, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0101", PhoneType = PhoneType.Work, IsPrimary = true }, new() { PhoneNumber = "+1-555-0102", PhoneType = PhoneType.Mobile, IsPrimary = false } },
                Addresses = { new() { Street = "100 Main St", City = "Seattle", State = "WA", PostalCode = "98101", Country = "USA", AddressType = AddressType.Work } },
                SocialProfiles = { new() { Platform = SocialPlatform.LinkedIn, ProfileUrl = "https://linkedin.com/in/alicejohnson" }, new() { Platform = SocialPlatform.GitHub, ProfileUrl = "https://github.com/alicejohnson" } },
                ContactGroups = { new() { GroupId = work.Id, AssignedAtUtc = now }, new() { GroupId = vip.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Bob", LastName = "Smith", JobTitle = "Product Designer", Company = "Pixel Studio",
                Notes = "UI/UX consultant.", IsFavorite = false, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0103", PhoneType = PhoneType.Mobile, IsPrimary = true } },
                Addresses = { new() { Street = "245 Oak Ave", City = "Portland", State = "OR", PostalCode = "97201", Country = "USA", AddressType = AddressType.Home } },
                SocialProfiles = { new() { Platform = SocialPlatform.Twitter, ProfileUrl = "https://twitter.com/bobsmith" } },
                ContactGroups = { new() { GroupId = work.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Clara", LastName = "Davis", JobTitle = "Architect", Company = "Skyline Design",
                Notes = "Sister-in-law.", IsFavorite = true, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0104", PhoneType = PhoneType.Mobile, IsPrimary = true }, new() { PhoneNumber = "+1-555-0105", PhoneType = PhoneType.Home, IsPrimary = false } },
                Addresses = { new() { Street = "78 Pine Rd", City = "Austin", State = "TX", PostalCode = "78701", Country = "USA", AddressType = AddressType.Home } },
                SocialProfiles = { new() { Platform = SocialPlatform.Instagram, ProfileUrl = "https://instagram.com/claradavis" } },
                ContactGroups = { new() { GroupId = family.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "David", LastName = "Wilson", JobTitle = "CTO", Company = "NovaTech",
                Notes = "Key investor and mentor.", IsFavorite = true, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0106", PhoneType = PhoneType.Work, IsPrimary = true } },
                Addresses = { new() { Street = "500 Market St", City = "San Francisco", State = "CA", PostalCode = "94105", Country = "USA", AddressType = AddressType.Work } },
                SocialProfiles = { new() { Platform = SocialPlatform.LinkedIn, ProfileUrl = "https://linkedin.com/in/davidwilson" }, new() { Platform = SocialPlatform.Website, ProfileUrl = "https://davidwilson.dev" } },
                ContactGroups = { new() { GroupId = vip.Id, AssignedAtUtc = now }, new() { GroupId = work.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Emma", LastName = "Brown", JobTitle = "Marketing Lead", Company = "BrightMedia",
                Notes = "College friend.", IsFavorite = false, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0107", PhoneType = PhoneType.Mobile, IsPrimary = true } },
                Addresses = { new() { Street = "12 Elm St", City = "Chicago", State = "IL", PostalCode = "60601", Country = "USA", AddressType = AddressType.Home } },
                SocialProfiles = { new() { Platform = SocialPlatform.Instagram, ProfileUrl = "https://instagram.com/emmabrown" } },
                ContactGroups = { new() { GroupId = friends.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Frank", LastName = "Miller", JobTitle = "DevOps Engineer", Company = "CloudScale",
                Notes = "Kubernetes specialist.", IsFavorite = false, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0108", PhoneType = PhoneType.Work, IsPrimary = true } },
                Addresses = { new() { Street = "890 Cedar Blvd", City = "Denver", State = "CO", PostalCode = "80202", Country = "USA", AddressType = AddressType.Work } },
                SocialProfiles = { new() { Platform = SocialPlatform.GitHub, ProfileUrl = "https://github.com/frankmiller" } },
                ContactGroups = { new() { GroupId = work.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Grace", LastName = "Lee", JobTitle = "Pediatrician", Company = "City Hospital",
                Notes = "Cousin.", IsFavorite = true, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0109", PhoneType = PhoneType.Mobile, IsPrimary = true } },
                Addresses = { new() { Street = "34 Maple Dr", City = "Boston", State = "MA", PostalCode = "02108", Country = "USA", AddressType = AddressType.Home } },
                SocialProfiles = { new() { Platform = SocialPlatform.LinkedIn, ProfileUrl = "https://linkedin.com/in/gracelee" } },
                ContactGroups = { new() { GroupId = family.Id, AssignedAtUtc = now }, new() { GroupId = vip.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Henry", LastName = "Taylor", JobTitle = "Freelance Writer", Company = null,
                Notes = "Hiking buddy.", IsFavorite = false, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0110", PhoneType = PhoneType.Mobile, IsPrimary = true } },
                Addresses = { new() { Street = "56 Birch Ln", City = "Boulder", State = "CO", PostalCode = "80302", Country = "USA", AddressType = AddressType.Home } },
                SocialProfiles = { new() { Platform = SocialPlatform.Website, ProfileUrl = "https://henrytaylor.blog" } },
                ContactGroups = { new() { GroupId = friends.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Isabella", LastName = "Martinez", JobTitle = "Data Scientist", Company = "InsightAI",
                Notes = "Collaborated on ML project.", IsFavorite = false, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0111", PhoneType = PhoneType.Work, IsPrimary = true }, new() { PhoneNumber = "+1-555-0112", PhoneType = PhoneType.Fax, IsPrimary = false } },
                Addresses = { new() { Street = "777 Tech Pkwy", City = "San Jose", State = "CA", PostalCode = "95110", Country = "USA", AddressType = AddressType.Work } },
                SocialProfiles = { new() { Platform = SocialPlatform.GitHub, ProfileUrl = "https://github.com/isamartinez" }, new() { Platform = SocialPlatform.LinkedIn, ProfileUrl = "https://linkedin.com/in/isamartinez" } },
                ContactGroups = { new() { GroupId = work.Id, AssignedAtUtc = now } }
            },
            new()
            {
                FirstName = "Jack", LastName = "Anderson", JobTitle = "Sales Director", Company = "GlobalReach",
                Notes = "Long-time friend.", IsFavorite = false, CreatedAtUtc = now, UpdatedAtUtc = now,
                Phones = { new() { PhoneNumber = "+1-555-0113", PhoneType = PhoneType.Mobile, IsPrimary = true } },
                Addresses = { new() { Street = "420 Sunset Blvd", City = "Los Angeles", State = "CA", PostalCode = "90028", Country = "USA", AddressType = AddressType.Other } },
                SocialProfiles = { new() { Platform = SocialPlatform.Twitter, ProfileUrl = "https://twitter.com/jackanderson" } },
                ContactGroups = { new() { GroupId = friends.Id, AssignedAtUtc = now } }
            }
        };

        await context.Contacts.AddRangeAsync(contacts);
        await context.SaveChangesAsync();
    }
}
