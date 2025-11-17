using Users.Domain.Common;

namespace Users.Domain.Entities;

public class UserAddress : Entity<Guid>
{
    public Guid UserId { get; private set; }
    public string Street { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public bool IsDefault { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;

    private UserAddress() { }

    private UserAddress(
        Guid userId,
        string street,
        string city,
        string state,
        string postalCode,
        string country,
        bool isDefault)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Street = street;
        City = city;
        State = state;
        PostalCode = postalCode;
        Country = country;
        IsDefault = isDefault;
        CreatedAt = DateTime.UtcNow;
    }

    public static UserAddress Create(
        Guid userId,
        string street,
        string city,
        string state,
        string postalCode,
        string country,
        bool isDefault = false)
    {
        return new UserAddress(userId, street, city, state, postalCode, country, isDefault);
    }

    public void SetAsDefault()
    {
        IsDefault = true;
    }

    public void RemoveDefault()
    {
        IsDefault = false;
    }
}