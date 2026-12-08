using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PropertiesV2.API.Requests;
using PropertiesV2.Application.Activity.Queries;

namespace PropertiesV2.API.Controllers
{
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

        [HttpGet]
        public async Task<IActionResult> GetProperties()
        {
            var query = _mapper.Map<GetPropertiesListQuery>(new GetPropertiesListRequest());
            var properties = await _mediator.Send(query);
            return Ok(properties);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateProperty([FromBody] CreateProperty command)
        //{
        //    var property = await _mediator.Send(command);
        //    return CreatedAtAction(nameof(GetProperties), new { id = property.PropertyId }, property);
        //}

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
    }
}

