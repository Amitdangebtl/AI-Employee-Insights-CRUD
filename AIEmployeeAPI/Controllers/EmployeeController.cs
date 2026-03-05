using AIEmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AIEmployeeAPI.Controllers
{
    [Route("api/employee")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AiemployeeInsightsContext _context;

        public EmployeeController(AiemployeeInsightsContext context)
        {
            _context = context;
        }

        [HttpGet("salaries-desc")]
        public IActionResult GetSalariesDesc()
        {
            return Ok(_context.Employees.OrderByDescending(e => e.Salary).ToList());
        }

        [HttpGet("avg-salary")]
        public IActionResult GetAvgSalary()
        {
            var count = _context.Employees.Count();
            if (count == 0) return Ok("AvgSalary - 0");

            var sum = _context.Employees.Sum(e => e.Salary);
            return Ok("AvgSalary - " + (sum / count));
        }

        [HttpGet("detect-spike/{multiplier}")]
        public IActionResult DetectSpike(double multiplier)
        {
            var count = _context.Employees.Count();
            if (count == 0) return Ok("SpikeCount - 0");

            var sum = _context.Employees.Sum(e => e.Salary);
            double avg = (double)sum / count;
            double threshold = avg * multiplier;

            int spike = _context.Employees.Count(e => e.Salary > threshold);
            return Ok("SpikeCount - " + spike);
        }

        [HttpGet("search/{name}")]
        public IActionResult SearchByName(string name)
        {
            var emp = _context.Employees
                      .OrderByDescending(e => e.Id)
                      .FirstOrDefault(e => EF.Functions.Like(e.Name, $"%{name}%"));

            if (emp == null) return NotFound("No employee found ❌");

            return Ok($"Found → {emp.Name} | Salary: {emp.Salary} | Dept: {emp.Department}");
        }

        [HttpPost("insert")]
        public IActionResult InsertEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return Ok("Insert - Success");
        }

        [HttpPut("update/{id}")]
        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound("Not Found");

            emp.Name = employee.Name;
            emp.Salary = employee.Salary;
            emp.Department = employee.Department;

            _context.SaveChanges();
            return Ok("Update - Success");
        }

        [HttpDelete("delete/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound("Not Found");

            _context.SalaryAnomalies.RemoveRange(
                _context.SalaryAnomalies.Where(a => a.EmployeeId == id)
            );

            _context.Employees.Remove(emp);
            _context.SaveChanges();

            return Ok("Delete - Success");
        }

        [HttpGet("dept-highest")]
        public IActionResult DeptHighestSalary()
        {
            return Ok(
                _context.Employees
                .GroupBy(e => e.Department)
                .Select(g => new {
                    Department = g.Key,
                    HighestSalary = g.Max(x => x.Salary),
                    Employee = g.OrderByDescending(x => x.Salary).First()
                })
                .ToList()
            );
        }
    }
}
