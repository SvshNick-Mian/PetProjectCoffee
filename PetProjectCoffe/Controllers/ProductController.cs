using Application.DTOs.Requests;
using Application.DTOs.Responses;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PetProjectCoffe.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(DetailsProductResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DetailsProductResponseDto>> Add([FromBody] AddProductRequestDto productRequest, CancellationToken ct)
        {
            var response = await _productService.AddAsync(productRequest, ct);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            await _productService.DeleteByIdAsync(id, ct);

            return NoContent();
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(DetailsProductResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetailsProductResponseDto>> Update([FromRoute] Guid id, [FromBody] UpdateProductRequestDto updateProduct, CancellationToken ct)
        {
            var response = await _productService.UpdateAsync(id, updateProduct, ct);

            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(DetailsProductResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<ActionResult<DetailsProductResponseDto>> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _productService.GetByIdAsync(id, ct);

            return Ok(response);
        }
    }
}
