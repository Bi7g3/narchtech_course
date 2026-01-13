using Application.Features.Categories.Commands.Create;
using Application.Features.Categories.Commands.Delete;
using Application.Features.Categories.Commands.Update;
using Application.Features.Categories.Queries.GetById;
using Application.Features.Categories.Queries.GetList;
using Application.Features.Sections.Commands.Create;
using Application.Features.Sections.Commands.Delete;
using Application.Features.Sections.Commands.Update;
using Application.Features.Sections.Queries.GetById;
using Application.Features.Sections.Queries.GetList;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;

namespace WebAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SectionsController : BaseController
{

    [HttpPost]
    public async Task<ActionResult<CreatedSectionResponse>> Add([FromBody] CreateSectionCommand command)
    {
        CreatedSectionResponse response = await Mediator.Send(command);
        return Created(uri: "", response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedSectionResponse>> Update([FromBody] UpdateSectionCommand command)
    {
        UpdatedSectionResponse response = await Mediator.Send(command);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedSectionResponse>> Delete([FromRoute] Guid id)
    {
        DeleteSectionCommand command = new() { Id = id };
        DeletedSectionResponse response = await Mediator.Send(command);
        return Ok(response);
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdSectionResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdSectionQuery query = new() { Id = id };
        GetByIdSectionResponse response = await Mediator.Send(query);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListSectionListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListSectionQuery query = new() { PageRequest = pageRequest };
        GetListResponse<GetListSectionListItemDto> response = await Mediator.Send(query);
        return Ok(response);
    }
}
