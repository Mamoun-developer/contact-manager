using ContactManager.Core.DTOs;
using ContactManager.Core.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ContactManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly IContactService _contactService;
    private readonly IValidator<CreateContactDto> _createValidator;
    private readonly IValidator<UpdateContactDto> _updateValidator;

    public ContactsController(
        IContactService contactService,
        IValidator<CreateContactDto> createValidator,
        IValidator<UpdateContactDto> updateValidator)
    {
        _contactService = contactService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ContactSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ContactSummaryDto>>> GetContacts(
        [FromQuery] ContactQueryParameters queryParams,
        CancellationToken cancellationToken)
    {
        var result = await _contactService.GetContactsAsync(queryParams, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContactDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContactDetailDto>> GetContactById(
        int id,
        CancellationToken cancellationToken)
    {
        var contact = await _contactService.GetContactByIdAsync(id, cancellationToken);
        if (contact is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Contact Not Found",
                Detail = $"Contact with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(contact);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContactDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContactDetailDto>> CreateContact(
        [FromBody] CreateContactDto dto,
        CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Errors);
        }

        var created = await _contactService.CreateContactAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetContactById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ContactDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContactDetailDto>> UpdateContact(
        int id,
        [FromBody] UpdateContactDto dto,
        CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Errors);
        }

        var updated = await _contactService.UpdateContactAsync(id, dto, cancellationToken);
        if (updated is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Contact Not Found",
                Detail = $"Contact with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(updated);
    }

    [HttpPatch("{id:int}/favorite")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleFavorite(
        int id,
        CancellationToken cancellationToken)
    {
        var isFavorite = await _contactService.ToggleFavoriteAsync(id, cancellationToken);
        if (!isFavorite.HasValue)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Contact Not Found",
                Detail = $"Contact with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(new { id, isFavorite = isFavorite.Value });
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteContact(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await _contactService.DeleteContactAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Contact Not Found",
                Detail = $"Contact with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }

        return NoContent();
    }
}
