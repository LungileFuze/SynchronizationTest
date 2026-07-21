using FleetManagement.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Controllers
{
    public class TestController : Controller
    {
            private readonly HrDbContext _hrContext;

            public TestController(HrDbContext hrContext)
            {
                _hrContext = hrContext;
            }

            [HttpGet]
            public async Task<IActionResult> GetStudents()
            {
                var students = await _hrContext.Students.ToListAsync();

                return Ok(students);
            }
        }
   
    }

