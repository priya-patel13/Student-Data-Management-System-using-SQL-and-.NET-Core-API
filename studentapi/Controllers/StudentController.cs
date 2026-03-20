using Microsoft.AspNetCore.Mvc;
using studentapi.data;

namespace studentapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            var data = _context.Students.ToList();
            return Ok(data);
        }
    }
}