using Admin.Application.Features.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Admin.API.Controllers
{
    [Authorize(Roles ="SuperAdmin, Admin")]
    [Route("api/admin/users")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        [Authorize(Roles="SuperAdmin")]
        public async Task<IActionResult>Create(CreateAdminUserCommand command)
        {
            var result = await _mediator.Send(command);
            if(!result.IsSuccess)
                return BadRequest(result.Error);
            return CreatedAtAction(nameof(GetById),
                new { id = result.Value },
                result.Value);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetByIdAdminUserQuery(id));
            if(!result.IsSuccess)
                return BadRequest(result.Error);
            return Ok(result);
        }
    }
}
