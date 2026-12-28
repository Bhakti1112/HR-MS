using Microsoft.AspNetCore.Mvc;

namespace HR_MS.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetDepartments()
        {
            return Ok("Department API is working!!!");
        }
    }
}
