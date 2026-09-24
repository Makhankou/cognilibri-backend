using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            // placeholder
            return Ok();
        }
    }
}
