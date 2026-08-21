namespace TechnicalQuestions.Application.Exceptions
{
    /// <summary>Thrown when a request conflicts with existing state, e.g. a duplicate email (maps to HTTP 409).</summary>
    public class ConflictException(string message) : Exception(message);
}
