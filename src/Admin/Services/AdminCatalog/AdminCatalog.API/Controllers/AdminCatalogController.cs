

using AdminCatalog.Application.Features.GetTypes;

namespace AdminCatalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminCatalogController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AdminCatalogController(IMediator mediator)
        {
            _mediator = mediator;

        }
        [HttpGet]
        
        public async Task<ActionResult>GetAll()
        {
            var product = await _mediator.Send(new GetProductsQuery());
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
        {
            var productId = await _mediator.Send(command);

            return CreatedAtAction(
                nameof(GetById),
                new { id = productId },
                null
            );
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult>Update(Guid Id,[FromBody]UpdateProductCommand command)
        {
            if (Id != command.Id)
                return BadRequest();
            await _mediator.Send(command);
            return NoContent(); 
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteProductCommand(id));
            return NoContent();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _mediator.Send(new GetProductCommand(id));
            return Ok(product);
        }
        [HttpGet("brands")]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _mediator.Send(new GetBrandsQuery());
            return Ok(brands);

        }
        [HttpGet("types")]
        public async Task<IActionResult> GetTypes()
        {
            var brands = await _mediator.Send(new GetTypesQuery());
            return Ok(brands);

        }
    }
}
