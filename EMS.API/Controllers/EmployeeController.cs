using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{

    [HttpPost]
    public IActionResult GetEmployees()
    {
        return Ok(new[]
        {
            new{Id = 1, Name = "Akshay", Role = "Developer"},
            new{Id = 2, Name = "Rahul", Role = "Tester"}
        });
    }
}
}