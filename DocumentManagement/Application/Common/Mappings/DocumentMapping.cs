using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Application.Common.Mappings
{
    public static class DocumentMapping
    {

        internal static async Task<DocumentDto> MapToDto(int id, IUnitOfWork uow, CancellationToken ct) {
            var doc = await uow.Repository<Document>()
                .Query().Where(d => d.DocumentId == id)
                .Select(d => new DocumentDto(
                    d.DocumentId,
                    d.Title,
                    d.Description,
                    d.AccessType.ToString(),
                    d.FileName,
                    d.SizeBytes,
                    d.ContentType,
                    d.UploadedBy,
                    d.CreatedDate,
                    d.LastModifiedDate,
                    d.Tags.Select(t => t.Tag!.TagName).ToArray()))
                .FirstOrDefaultAsync(ct);
            return doc;
        }
    }
}
