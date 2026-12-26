namespace Tenant.Application.Exceptions;

public class PhoneNumberAlreadyUsedException(string phoneNumber) : Exception($"Another restaurant already uses the phone number {phoneNumber}.");
