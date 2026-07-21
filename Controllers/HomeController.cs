
using Microsoft.AspNetCore.Mvc;
using FleetManagement.Data;
using Microsoft.EntityFrameworkCore;
using FleetManagement.Services;

namespace FleetManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HrDbContext _hrContext;
        private readonly EmployeeSyncService _employeeSyncService;

        public HomeController(ILogger<HomeController> logger, HrDbContext hrContext, EmployeeSyncService employeeSyncService)
        {
            _logger = logger;
            _hrContext = hrContext;
            _employeeSyncService = employeeSyncService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        public async Task<IActionResult> TestHrConnection()
        {
            var students = await _hrContext.Students.ToListAsync();

            return View(students);
        }

        public async Task<IActionResult> SyncEmployees()
        {
            var result = await _employeeSyncService.SyncEmployeesAsync();

            return Content($"Inserted: {result.Inserted}, Updated: {result.Updated}, Inactivated: {result.Inactivated}");


        }



    }
}
