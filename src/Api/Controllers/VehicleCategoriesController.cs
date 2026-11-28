using Application.Abstractions;
using Application.Commands;
using Application.Errors;
using Api.Errors;
using Api.Models;
using Domain.VehicleCategories;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Api.Controllers;
[ApiController]
[Route("vehicle-categories")]
public sealed class VehicleCategoriesController(ISender sender, IVehicleCategoryQueries queries,
    ILogger<VehicleCategoriesController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryRequest request, CancellationToken ct) =>
        (await sender.Send(new CreateVehicleCategory(request.Name),ct)).Match<IActionResult>(
            category => CreatedAtAction(nameof(Get),new { id=category.Id.Value },CategoryResponse.FromDomainModel(category)),
            error => error.ToHttp(logger));
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        if (id == Guid.Empty)
        { ModelState.AddModelError(nameof(id),"Id must not be empty."); return ValidationProblem(ModelState); }
        return (await queries.FindAsync(new VehicleCategoryId(id),ct)).Match<IActionResult>(
            category => Ok(CategoryResponse.FromDomainModel(category)),
            () => new VehicleCategoryError.NotFound(new VehicleCategoryId(id)).ToHttp(logger));
    }
}
