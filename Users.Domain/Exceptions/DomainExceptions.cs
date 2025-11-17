namespace Users.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public class InvalidEmailException : DomainException
{
    public InvalidEmailException(string message) : base(message) { }
}

public class InvalidUsernameException : DomainException
{
    public InvalidUsernameException(string message) : base(message) { }
}

public class InvalidPhoneNumberException : DomainException
{
    public InvalidPhoneNumberException(string message) : base(message) { }
}

public class UserNotFoundException : DomainException
{
    public UserNotFoundException(string message) : base(message) { }
}

public class UserAlreadyExistsException : DomainException
{
    public UserAlreadyExistsException(string message) : base(message) { }
}