using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertiesV2.API.Requests;
using PropertiesV2.Application.Activity.Commands;
using PropertiesV2.Application.Activity.Queries;

namespace PropertiesV2.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public PropertiesController(IMapper mapper, IMediator mediator)
        {
            _mapper = mapper;
            _mediator = mediator;
        }

        [Authorize(Policy = "read:properties")]
        [HttpGet]
        public async Task<IActionResult> GetProperties()
        {
            var query = _mapper.Map<GetPropertiesListQuery>(new GetPropertiesListRequest());
            var properties = await _mediator.Send(query);
            return Ok(properties);
        }

        [Authorize(Policy = "read:properties")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProperty(int id)
        {
            var query = _mapper.Map<GetPropertyByIdQuery>(new GetPropertyByIdRequest { PropertyId = id });

            var property = await _mediator.Send(query);

            if (property == null)
            {
                return NotFound();
            }

            return Ok(property);
        }

        [Authorize(Policy = "write:properties")]
        [HttpPost]
        public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyRequest command)
        {
            var cmd = _mapper.Map<CreatePropertyCommand>(command);
            var property = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(GetProperty), new { id = property.PropertyId }, property);
        }

        [Authorize(Policy = "write:properties")]
        [HttpPut]
        public async Task<IActionResult> UpdateProperty([FromBody] UpdatePropertyRequest command)
        {
            var cmd = _mapper.Map<UpdatePropertyCommand>(command);
            var property = await _mediator.Send(cmd);
            return Ok(property);
        }

        [Authorize(Policy = "delete:properties")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var cmd = _mapper.Map<DeletePropertyCommand>(new DeletePropertyRequest { PropertyId = id });
            await _mediator.Send(cmd);
            return NoContent();
        }
    }
}

