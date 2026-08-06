using MediatR;
using Microsoft.AspNetCore.Mvc;
using PragyaAI.Application.Common.Pagination;
using PragyaAI.Application.Features.Tenants.Commands.ActivateTenant;
using PragyaAI.Application.Features.Tenants.Commands.CreateTenant;
using PragyaAI.Application.Features.Tenants.Commands.DeactivateTenant;
using PragyaAI.Application.Features.Tenants.Commands.UpdateTenant;
using PragyaAI.Application.Features.Tenants.DTOs;
using PragyaAI.Application.Features.Tenants.Queries.GetTenantById;
using PragyaAI.Application.Features.Tenants.Queries.GetTenants;

namespace PragyaAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TenantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TenantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Returns a paginated list of tenants.
    /// </summary>
    /// <param name="query">Paging and filtering parameters.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Paginated tenant list.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TenantListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TenantListDto>>> GetTenants(
        [FromQuery] GetTenantsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(result);
    }


    /// <summary>
    /// Returns a tenant by its identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TenantDto>> GetTenantById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tenant = await _mediator.Send(
            new GetTenantByIdQuery(id),
            cancellationToken);

        if (tenant is null)
        {
            return NotFound();
        }

        return Ok(tenant);
    }

    /// <summary>
    /// Creates a new tenant.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> CreateTenant(
        [FromBody] CreateTenantCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(
            nameof(GetTenantById),
            new { id = result.Value },
            result.Value);
    }

    /// <summary>
    /// Updates an existing tenant.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTenant(
        Guid id,
        [FromBody] UpdateTenantCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest("Route id does not match request id.");
        }

        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return NoContent();
    }

    /// <summary>
    /// Activates a tenant.
    /// </summary>
    [HttpPatch("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateTenant(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ActivateTenantCommand(id),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return NoContent();
    }

    /// <summary>
    /// Deactivates a tenant.
    /// </summary>
    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateTenant(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeactivateTenantCommand(id),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return NoContent();
    }
}