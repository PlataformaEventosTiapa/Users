using Users.Domain.Common;
using Users.Domain.Enums;
using Users.Domain.ValueObjects;

namespace Users.Domain.Entities;

public class User : Entity<Guid>
{
    public string KeycloakId { get; private set; } = string.Empty;
    public Username Username { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public PhoneNumber? PhoneNumber { get; private set; }
    public string? ProfileImageUrl { get; private set; }
    public string? Bio { get; private set; }
    public UserStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    // Constructor privado para EF Core
    private User() { }

    private User(
        Guid id,
        string keycloakId,
        Username username,
        Email email,
        string firstName,
        string lastName)
    {
        Id = id;
        KeycloakId = keycloakId;
        Username = username;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        Status = UserStatus.Active;
        CreatedAt = DateTime.UtcNow;
    }

    public static User Create(
        string keycloakId,
        string username,
        string email,
        string firstName,
        string lastName)
    {
        var usernameVO = Username.Create(username);
        var emailVO = Email.Create(email);

        return new User(
            Guid.NewGuid(),
            keycloakId,
            usernameVO,
            emailVO,
            firstName,
            lastName
        );
    }

    public void UpdateProfile(
        string firstName,
        string lastName,
        string? phoneNumber,
        string? bio)
    {
        FirstName = firstName;
        LastName = lastName;
        
        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            PhoneNumber = ValueObjects.PhoneNumber.Create(phoneNumber);
        }
        
        Bio = bio;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateProfileImage(string imageUrl)
    {
        ProfileImageUrl = imageUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Status = UserStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Suspend()
    {
        Status = UserStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        Status = UserStatus.Deleted;
        UpdatedAt = DateTime.UtcNow;
    }
}