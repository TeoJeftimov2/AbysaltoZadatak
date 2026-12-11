namespace AbySalto.Mid.Domain.Exceptions;

/// <summary>
/// Thrown when a domain invariant would be violated.
/// </summary>
public class DomainException(string message) : Exception(message);
