namespace DocumentManagement.Application.Common.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entity, object? key = null)
            : base(key is null ? $"{entity} not found." : $"{entity} '{key}' not found.") { }
    }
}
