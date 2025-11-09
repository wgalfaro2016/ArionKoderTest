namespace DocumentManagement.Application.Common.Exceptions
{
    public class ForbiddenException: Exception
    {
        public ForbiddenException(string? message = null)
        : base(message ?? "You don't have permission to perform this action.") { }
    }
}
