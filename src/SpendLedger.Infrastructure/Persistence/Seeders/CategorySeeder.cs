using Microsoft.EntityFrameworkCore;
using SpendLedger.Domain.Entities;
using SpendLedger.Domain.Enums;

namespace SpendLedger.Infrastructure.Persistence.Seeders;

public static class CategorySeeder
{
    public static void SeedCategories(ModelBuilder modelBuilder)
    {
        var needs = new (string Name, int Order)[]
        {
            ("Rent", 1),
            ("Electricity", 2),
            ("Necessaries & Water", 3),
            ("Groceries", 4),
            ("Transportation", 5),
            ("Meals", 6),
            ("Wifi & Mobile", 7),
            ("Health & Wellness", 8),
            ("Shopping", 9),
            ("Discretionary", 10),
            ("Recreational", 11),
            ("Eggs", 12)
        };

        var wants = new (string Name, int Order)[]
        {
            ("Dining Out", 1),
            ("Movies", 2),
            ("Shopping", 3),
            ("Vacation", 4),
            ("Unnecessary", 5),
            ("Subscriptions & Bills", 6),
            ("Snacks", 7)
        };

        var categories = new List<Category>();
        var sortOrder = 1;

        foreach (var (name, _) in needs)
        {
            categories.Add(new Category
            {
                Id = GenerateDeterministicGuid($"NEEDS-{name}"),
                UserId = null,
                Name = name,
                Kind = CategoryKind.Expense,
                Bucket = SpendingBucket.Needs,
                SortOrder = sortOrder++,
                IsSystem = true,
                IsActive = true,
                CreatedUtc = new DateTime(2024, 4, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }

        foreach (var (name, _) in wants)
        {
            categories.Add(new Category
            {
                Id = GenerateDeterministicGuid($"WANTS-{name}"),
                UserId = null,
                Name = name,
                Kind = CategoryKind.Expense,
                Bucket = SpendingBucket.Wants,
                SortOrder = sortOrder++,
                IsSystem = true,
                IsActive = true,
                CreatedUtc = new DateTime(2024, 4, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }

        modelBuilder.Entity<Category>().HasData(categories);
    }

    private static Guid GenerateDeterministicGuid(string input)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes($"SpendLedger-{input}"));
        return new Guid(hash);
    }
}
