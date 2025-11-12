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
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Produces("application/json")]
    public class DocumentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DocumentsController(IMediator mediator) => _mediator = mediator;


        [HttpPost, DisableRequestSizeLimit, Authorize]
        [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<DocumentDto>> Upload(
            [FromForm] UploadDocumentCommand cmd,
            CancellationToken ct) {
            var dto = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(Details), new { id = dto.DocumentId }, dto); 
        }

        [HttpGet, Authorize]
        [ProducesResponseType(typeof(IReadOnlyList<DocumentListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IReadOnlyList<DocumentListItemDto>>> List(
            [FromQuery] string? tag,
            CancellationToken ct) {
            var items = await _mediator.Send(new GetAccessibleDocumentsQuery(tag), ct);
            return Ok(items);
        }

        [HttpGet("{id:int}/download"), Authorize]
        [Produces("application/octet-stream")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Download(
                                                  [FromRoute] int id,
                                                  [FromQuery] bool inline = false,
                                                  CancellationToken ct = default) {
       
            var result = await _mediator.Send(new DownloadDocumentQuery(id), ct);

            
            var fileName = result.FileName ?? $"document-{id}";
            var contentType = string.IsNullOrWhiteSpace(result.ContentType)
                ? "application/octet-stream"
                : result.ContentType;

            if (inline) {

                Response.Headers.ContentDisposition = $"inline; filename=\"{fileName}\"";
                return File(result.Stream, contentType, enableRangeProcessing: true);
            }

            return File(result.Stream, contentType, fileName, enableRangeProcessing: true);
        }

        [HttpGet("{id}"), Authorize]
        [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DocumentDto>> Details(
            [FromRoute] int id,
            CancellationToken ct) {
            var dto = await _mediator.Send(new GetDocumentDetailsQuery(id), ct);
            return Ok(dto);
        }

        [HttpPut, Authorize]
        [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<DocumentDto>> Edit(
            [FromBody] UpdateDocumentMetadataCommand body,
            CancellationToken ct) {
            var dto = await _mediator.Send(body , ct);
            return Ok(dto);
        }

        [HttpDelete("{id}"), Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken ct) {
            await _mediator.Send(new DeleteDocumentCommand(id), ct);
            return NoContent();
        }

        [HttpGet("search"), Authorize]
        [ProducesResponseType(typeof(PagedResult<DocumentListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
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
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Share(
            [FromBody] ShareDocumentCommand body,
            CancellationToken ct) {
            await _mediator.Send(new ShareDocumentCommand(body.DocumentId, body.UserId, body.AccessLevel, body.ExpiresAtUtc), ct);
            return NoContent();
        }

        [HttpPost("unshare"), Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Unshare(
            [FromBody] RevokeShareCommand body,
            CancellationToken ct) {
            await _mediator.Send(new RevokeShareCommand(body.DocumentId, body.UserId), ct);
            return NoContent();
        }
    }
}
