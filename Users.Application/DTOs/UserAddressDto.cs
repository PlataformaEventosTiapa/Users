namespace Users.Application.DTOs;

public record UserAddressDto(
    Guid Id,
    Guid UserId,
    string Street,
    string City,
    string State,
    string PostalCode,
    string Country,
    bool IsDefault,
    DateTime CreatedAt
);

public record CreateAddressDto(
    string Street,
    string City,
    string State,
    string PostalCode,
    string Country,
    bool IsDefault
);