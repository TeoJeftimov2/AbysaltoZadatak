namespace AbySalto.Mid.Application.Exceptions;

/// <summary>
/// Base type for expected application errors. The API layer maps each subtype to an HTTP status code.
/// </summary>
public abstract class AppException(string message, Exception? innerException = null)
    : Exception(message, innerException);

/// <summary>The requested resource does not exist (404).</summary>
public class NotFoundException(string message) : AppException(message);

/// <summary>The request conflicts with existing state, e.g. a duplicate username (409).</summary>
public class ConflictException(string message, Exception? innerException = null)
    : AppException(message, innerException);

/// <summary>The caller is not authenticated or supplied invalid credentials (401).</summary>
public class UnauthorizedException(string message) : AppException(message);

/// <summary>A dependency outside this application (e.g. DummyJSON) failed (503).</summary>
public class ExternalServiceException(string message, Exception? innerException = null)
    : AppException(message, innerException);
