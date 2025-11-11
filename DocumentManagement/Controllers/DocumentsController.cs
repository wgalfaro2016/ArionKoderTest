using DocumentManagement.Application.Common.Models;
using DocumentManagement.Application.Documents.Commands;
using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Application.Documents.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.Controllers
{
    [ApiController]
    [Route("documents")]
    public class DocumentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DocumentsController(IMediator mediator) => _mediator = mediator;


        [HttpPost, DisableRequestSizeLimit, Authorize]
        public async Task<ActionResult<DocumentDto>> Upload(
            [FromForm] UploadDocumentCommand cmd,
            CancellationToken ct) {
            var dto = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(Details), new { id = dto.DocumentId }, dto); 
        }

        [HttpGet, Authorize]
        public async Task<ActionResult<IReadOnlyList<DocumentListItemDto>>> List(
            [FromQuery] string? tag,
            CancellationToken ct) {
            var items = await _mediator.Send(new GetAccessibleDocumentsQuery(tag), ct);
            return Ok(items);
        }

        [HttpGet("{id}"), Authorize]
        public async Task<ActionResult<DocumentDto>> Details(
            [FromRoute] int id,
            CancellationToken ct) {
            var dto = await _mediator.Send(new GetDocumentDetailsQuery(id), ct);
            return Ok(dto);
        }

        [HttpPut("{id}"), Authorize]
        public async Task<ActionResult<DocumentDto>> Edit(
            [FromRoute] int id,
            [FromBody] UpdateDocumentMetadataCommand body,
            CancellationToken ct) {
            var dto = await _mediator.Send(body with { DocumentId = id }, ct);
            return Ok(dto);
        }

        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken ct) {
            await _mediator.Send(new DeleteDocumentCommand(id), ct);
            return NoContent();
        }

        [HttpGet("search"), Authorize]
        public async Task<ActionResult<PagedResult<DocumentListItemDto>>> Search(
            [FromQuery] string query,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default
        ) 
        {
            var result = await _mediator.Send(new SearchDocumentsQuery(query ?? string.Empty, page, pageSize), ct);
            return Ok(result);
        }

        [HttpPost("share"), Authorize]
        public async Task<IActionResult> Share(
            [FromBody] ShareDocumentCommand body,
            CancellationToken ct) {
            await _mediator.Send(new ShareDocumentCommand(body.DocumentId, body.UserId, body.AccessLevel, body.ExpiresAtUtc), ct);
            return NoContent();
        }

        [HttpPost("unshare"), Authorize]
        public async Task<IActionResult> Unshare(
            [FromBody] RevokeShareCommand body,
            CancellationToken ct) {
            await _mediator.Send(new RevokeShareCommand(body.DocumentId, body.UserId), ct);
            return NoContent();
        }
    }
}
