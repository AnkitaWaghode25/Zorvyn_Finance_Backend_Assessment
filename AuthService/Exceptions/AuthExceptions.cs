namespace AuthService.Exceptions;

public class InvalidCredentialsException(string message = "Invalid credentials.") : Exception(message);

public class AccountInactiveException(string message = "Account is inactive.") : Exception(message);
