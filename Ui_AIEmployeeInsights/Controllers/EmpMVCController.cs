using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace AIEmployeeAPI.Controllers
{
    [Route("")]
    [Route("empmvc/[action]")]
    public class EmpMVCController : Controller
    {
        private readonly HttpClient _client = new HttpClient();
        private const string BASE = "https://localhost:7196/api/employee/";

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Views/Employee/Index.cshtml");
        }

        public async Task<IActionResult> SalariesDesc()
        {
            var r = await _client.GetAsync(BASE + "salaries-desc");
            return Content(await r.Content.ReadAsStringAsync(), "application/json");
        }

        public async Task<IActionResult> AvgSalary()
        {
            var r = await _client.GetAsync(BASE + "avg-salary");
            return Content(await r.Content.ReadAsStringAsync(), "text/plain");
        }

        public async Task<IActionResult> DetectSpike(double multiplier)
        {
            var r = await _client.GetAsync(BASE + "detect-spike/" + multiplier);
            return Content(await r.Content.ReadAsStringAsync(), "text/plain");
        }


        public async Task<IActionResult> Search(string name)
        {
            var r = await _client.GetAsync(BASE + "search/" + name);
            if (r.StatusCode == HttpStatusCode.NotFound)
                return Content("No employee found ❌", "text/plain");

            return Content(await r.Content.ReadAsStringAsync(), "text/plain");
        }

        [HttpPost]
        public async Task<IActionResult> Insert(string Name, int Salary, string Department)
        {
            var obj = new { name = Name, salary = Salary, department = Department };
            await _client.PostAsync(BASE + "insert",
                new StringContent(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json"));

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, string Name, int Salary, string Department)
        {
            var obj = new { id = id, name = Name, salary = Salary, department = Department };
            var r = await _client.PutAsync(BASE + "update/" + id,
                new StringContent(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json"));

            if (r.StatusCode != HttpStatusCode.OK)
                return Content("Update Failed ❌", "text/plain");

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync(BASE + "delete/" + id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeptHighest()
        {
            var r = await _client.GetAsync(BASE + "dept-highest");
            return Content(await r.Content.ReadAsStringAsync(), "application/json");
        }
    }
}
