// Users.Tests.Unit/Domain/Entities/UserPreferencesTests.cs
using Users.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Users.Tests.Unit.Domain.Entities;

public class UserPreferencesTests
{
    [Fact]
    public void CreateDefault_ShouldSetDefaultValues()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var preferences = UserPreferences.CreateDefault(userId);

        // Assert
        preferences.Should().NotBeNull();
        preferences.Id.Should().NotBeEmpty();
        preferences.UserId.Should().Be(userId);
        preferences.EmailNotifications.Should().BeTrue();
        preferences.PushNotifications.Should().BeTrue();
        preferences.SmsNotifications.Should().BeFalse();
        preferences.PreferredLanguage.Should().Be("es");
        preferences.FavoriteCategories.Should().BeEmpty();
        preferences.Interests.Should().BeEmpty();
        preferences.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        preferences.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void UpdateCategories_ShouldUpdateCategoriesAndTimestamp()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        var beforeUpdate = DateTime.UtcNow;
        var categories = new List<string> { "Music", "Sports", "Technology" };

        // Act
        preferences.UpdateCategories(categories);

        // Assert
        preferences.FavoriteCategories.Should().BeEquivalentTo(categories);
        preferences.UpdatedAt.Should().NotBeNull();
        preferences.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
    }

    [Fact]
    public void UpdateCategories_WithEmptyList_ShouldSetEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateCategories(new List<string> { "Music", "Sports" });

        // Act
        preferences.UpdateCategories(new List<string>());

        // Assert
        preferences.FavoriteCategories.Should().BeEmpty();
        preferences.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateCategories_WithNull_ShouldSetEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateCategories(new List<string> { "Music" });

        // Act
        preferences.UpdateCategories(null!);

        // Assert
        preferences.FavoriteCategories.Should().BeEmpty();
    }

    [Fact]
    public void UpdateInterests_ShouldUpdateInterestsAndTimestamp()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        var beforeUpdate = DateTime.UtcNow;
        var interests = new List<string> { "Rock", "Football", "Programming" };

        // Act
        preferences.UpdateInterests(interests);

        // Assert
        preferences.Interests.Should().BeEquivalentTo(interests);
        preferences.UpdatedAt.Should().NotBeNull();
        preferences.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
    }

    [Fact]
    public void UpdateInterests_WithEmptyList_ShouldSetEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateInterests(new List<string> { "Rock", "Jazz" });

        // Act
        preferences.UpdateInterests(new List<string>());

        // Assert
        preferences.Interests.Should().BeEmpty();
        preferences.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateInterests_WithNull_ShouldSetEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateInterests(new List<string> { "Rock" });

        // Act
        preferences.UpdateInterests(null!);

        // Assert
        preferences.Interests.Should().BeEmpty();
    }

    [Fact]
    public void UpdateNotificationSettings_ShouldUpdateAllSettingsAndTimestamp()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        var beforeUpdate = DateTime.UtcNow;

        // Act
        preferences.UpdateNotificationSettings(false, true, false);

        // Assert
        preferences.EmailNotifications.Should().BeFalse();
        preferences.SmsNotifications.Should().BeTrue();
        preferences.PushNotifications.Should().BeFalse();
        preferences.UpdatedAt.Should().NotBeNull();
        preferences.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
    }

    [Fact]
    public void UpdateNotificationSettings_WithAllTrue_ShouldEnableAll()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        // Act
        preferences.UpdateNotificationSettings(true, true, true);

        // Assert
        preferences.EmailNotifications.Should().BeTrue();
        preferences.SmsNotifications.Should().BeTrue();
        preferences.PushNotifications.Should().BeTrue();
    }

    [Fact]
    public void UpdateNotificationSettings_WithAllFalse_ShouldDisableAll()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        // Act
        preferences.UpdateNotificationSettings(false, false, false);

        // Assert
        preferences.EmailNotifications.Should().BeFalse();
        preferences.SmsNotifications.Should().BeFalse();
        preferences.PushNotifications.Should().BeFalse();
    }

    [Fact]
    public void UpdateLanguage_ShouldUpdateLanguageAndTimestamp()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        var beforeUpdate = DateTime.UtcNow;

        // Act
        preferences.UpdateLanguage("en");

        // Assert
        preferences.PreferredLanguage.Should().Be("en");
        preferences.UpdatedAt.Should().NotBeNull();
        preferences.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
    }

    [Theory]
    [InlineData("en")]
    [InlineData("es")]
    [InlineData("fr")]
    [InlineData("de")]
    [InlineData("pt")]
    public void UpdateLanguage_WithDifferentLanguages_ShouldStoreCorrectly(string language)
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        // Act
        preferences.UpdateLanguage(language);

        // Assert
        preferences.PreferredLanguage.Should().Be(language);
    }

    [Fact]
    public void UpdateCategories_CalledMultipleTimes_ShouldKeepLatest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        // Act
        preferences.UpdateCategories(new List<string> { "Music" });
        preferences.UpdateCategories(new List<string> { "Sports" });
        preferences.UpdateCategories(new List<string> { "Technology" });

        // Assert
        preferences.FavoriteCategories.Should().ContainSingle();
        preferences.FavoriteCategories.Should().Contain("Technology");
    }

    [Fact]
    public void UpdateInterests_CalledMultipleTimes_ShouldKeepLatest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        // Act
        preferences.UpdateInterests(new List<string> { "Rock" });
        preferences.UpdateInterests(new List<string> { "Jazz" });
        preferences.UpdateInterests(new List<string> { "Classical" });

        // Assert
        preferences.Interests.Should().ContainSingle();
        preferences.Interests.Should().Contain("Classical");
    }

    [Fact]
    public void Equals_WithSameId_ShouldReturnTrue()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();
        var preferences1 = UserPreferences.CreateDefault(userId1);
        var preferences2 = UserPreferences.CreateDefault(userId2);

        var sharedId = Guid.NewGuid();
        typeof(UserPreferences).GetProperty("Id")!.SetValue(preferences1, sharedId);
        typeof(UserPreferences).GetProperty("Id")!.SetValue(preferences2, sharedId);

        // Act & Assert
        preferences1.Should().Be(preferences2);
    }

    [Fact]
    public void Equals_WithDifferentId_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences1 = UserPreferences.CreateDefault(userId);
        var preferences2 = UserPreferences.CreateDefault(userId);

        // Act & Assert
        preferences1.Should().NotBe(preferences2);
    }

    [Fact]
    public void GetHashCode_WithSameId_ShouldReturnSameHashCode()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();
        var preferences1 = UserPreferences.CreateDefault(userId1);
        var preferences2 = UserPreferences.CreateDefault(userId2);

        var sharedId = Guid.NewGuid();
        typeof(UserPreferences).GetProperty("Id")!.SetValue(preferences1, sharedId);
        typeof(UserPreferences).GetProperty("Id")!.SetValue(preferences2, sharedId);

        // Act & Assert
        preferences1.GetHashCode().Should().Be(preferences2.GetHashCode());
    }

    [Fact]
    public void UpdatedAt_ShouldBeNullInitially()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var preferences = UserPreferences.CreateDefault(userId);

        // Assert
        preferences.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void UpdatedAt_ShouldBeSetAfterAnyUpdate()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdatedAt.Should().BeNull();

        // Act
        preferences.UpdateLanguage("en");

        // Assert
        preferences.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void MultipleUpdates_ShouldUpdateTimestampEachTime()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        // Act & Assert
        preferences.UpdateCategories(new List<string> { "Music" });
        var firstUpdate = preferences.UpdatedAt;
        firstUpdate.Should().NotBeNull();

        Thread.Sleep(100);

        preferences.UpdateInterests(new List<string> { "Rock" });
        var secondUpdate = preferences.UpdatedAt;
        secondUpdate.Should().BeAfter(firstUpdate!.Value);

        Thread.Sleep(100);

        preferences.UpdateLanguage("en");
        var thirdUpdate = preferences.UpdatedAt;
        thirdUpdate.Should().BeAfter(secondUpdate!.Value);
    }

    [Fact]
    public void UpdateCategories_WithManyCategories_ShouldStoreAll()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        var categories = new List<string>
        {
            "Music", "Sports", "Technology", "Travel", "Food",
            "Movies", "Books", "Gaming", "Art", "Science"
        };

        // Act
        preferences.UpdateCategories(categories);

        // Assert
        preferences.FavoriteCategories.Should().HaveCount(10);
        preferences.FavoriteCategories.Should().BeEquivalentTo(categories);
    }

    [Fact]
    public void UpdateInterests_WithManyInterests_ShouldStoreAll()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        var interests = new List<string>
        {
            "Rock", "Football", "Programming", "Hiking", "Cooking",
            "Photography", "Writing", "Dancing", "Painting", "Yoga"
        };

        // Act
        preferences.UpdateInterests(interests);

        // Assert
        preferences.Interests.Should().HaveCount(10);
        preferences.Interests.Should().BeEquivalentTo(interests);
    }
}