using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryApp.Api.Requests;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    public class CategoriesController : ApiControllerBase
    {
        private readonly ICategoryService _categories;

        public CategoriesController(ICategoryService categories)
        {
            _categories = categories;
        }
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _categories.GetAllAsync(cancellationToken));
        }

        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPost]
        [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoryDto>> Create(
            CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _categories.CreateAsync(request, cancellationToken);

            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : ToProblem(result.Error);
        }

        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPut("{id:int}")]
        [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoryDto>> Update(
            int id,
            UpdateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _categories.UpdateAsync(id, request, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }

        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _categories.DeleteAsync(id, cancellationToken);

            return result.IsSuccess
                ? NoContent()
                : ToProblem(result.Error);
        }
    }
}
