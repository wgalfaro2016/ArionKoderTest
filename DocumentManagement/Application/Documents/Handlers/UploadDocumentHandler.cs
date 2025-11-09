using DocumentManagement.Application.Documents.Commands;
using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using DocumentManagement.Application.Common.Mappings;
using DocumentManagement.Application.Common.Interfaces;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class UploadDocumentHandler : IRequestHandler<UploadDocumentCommand, DocumentDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IDocumentStorageService _storage; 
        private readonly ICurrentUser _current;

        static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".docx", ".txt" };
        const long MaxBytes = 10 * 1024 * 1024;

        public UploadDocumentHandler(IUnitOfWork uow, IDocumentStorageService storage, ICurrentUser current) { _uow = uow; _storage = storage; _current = current; }

        public async Task<DocumentDto> Handle(UploadDocumentCommand r, CancellationToken ct) {
            if (r.File.Length <= 0 || r.File.Length > MaxBytes) throw new ValidationException("File size must be <= 10MB.");
            var ext = Path.GetExtension(r.File.FileName);
            if (!Allowed.Contains(ext)) throw new ValidationException("Only PDF, DOCX, TXT are allowed.");


            await using var stream = r.File.OpenReadStream();
            await _storage.SaveAsync(r.File.FileName, stream, ct);
            var me = _current.UserId!;

   
            var doc = new Document(
                title: r.Title.Trim(),
                description: r.Description,
                accessType: r.AccessType,         
                fileName: r.File.FileName,
                contentType: r.File.ContentType,
                sizeBytes: r.File.Length,
                uploadedBy: me
            );
            await _uow.Repository<Document>().AddAsync(doc, ct);
            await _uow.SaveChangesAsync(ct);
            var tagRepo = _uow.Repository<Tag>();
            var linkRepo = _uow.Repository<DocumentTag>();

            if (r.Tags?.Length > 0) {
                foreach (var name in r.Tags
                    .Select(t => t.Trim())
                    .Where(t => t.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase)) {
                    
                    var tag = await tagRepo.Query().FirstOrDefaultAsync(x => x.TagName == name, ct);

                    
                    if (tag is null) {
                        tag = new Tag(name);
                        await tagRepo.AddAsync(tag, ct);
                        await _uow.SaveChangesAsync(ct); 
                    }

                    
                    await linkRepo.AddAsync(new DocumentTag(doc.DocumentId, tag.TagId, _current.UserId), ct);
                }

                await _uow.SaveChangesAsync(ct);
            }


            await _uow.Repository<AuditLog>().AddAsync(new AuditLog(
                                                                   action: "UPLOAD",
                                                                   entityType: "Document",
                                                                   entityId: doc.DocumentId.ToString(),
                                                                   userId: _current.UserId,
                                                                   summary: doc.FileName
                                                               ), ct);
            await _uow.SaveChangesAsync(ct);

            return await DocumentMapping.MapToDto(doc.DocumentId, _uow, ct);
        }
    }
}
