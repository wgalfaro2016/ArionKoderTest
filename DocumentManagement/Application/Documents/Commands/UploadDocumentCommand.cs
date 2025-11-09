using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.Application.Documents.Commands
{
    public record UploadDocumentCommand : IRequest<DocumentDto>
    {
        [FromForm] public required IFormFile File { get; init; }
        [FromForm] public required string Title { get; init; }
        [FromForm] public string? Description { get; init; }
        [FromForm] public AccessType AccessType { get; init; } = AccessType.Private;
        [FromForm] public string[]? Tags { get; init; }
    }
}
