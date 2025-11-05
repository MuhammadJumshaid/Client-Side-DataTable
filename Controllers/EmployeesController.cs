using Microsoft.AspNetCore.Mvc;
using Data_Table.Models;
using Microsoft.EntityFrameworkCore;

namespace Data_Table.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LoadData()
        {
            // Read values sent by DataTable
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            // Convert start & length to integers
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Get data from database
            var query = _context.Employees.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(e => e.Name.Contains(searchValue) || e.City.Contains(searchValue));
            }

            // Count records
            int recordsTotal = await query.CountAsync();

            // Paging
            var data = await query.Skip(skip).Take(pageSize).ToListAsync();

            // Return response to DataTable
            return Json(new { draw, recordsFiltered = recordsTotal, recordsTotal, data });
        }
    }
}
