using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EMS.Data;
using EMS.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Controllers
{
    [Authorize(Roles = "HR,Admin")]
    public class HRController : Controller
    {
        private readonly AdoHelper _ado;

        public HRController(AdoHelper ado)
        {
            _ado = ado;
        }

        public async Task<IActionResult> Dashboard()
        {
            var dt = await _ado.ExecuteQueryAsync("sp_GetEmployees");
            var employees = MapEmployees(dt);
            
            // Stats for Charts
            ViewBag.TotalEmployees = employees.Count;
            ViewBag.DeptData = employees.GroupBy(e => e.Department)
                                      .Select(g => new { Name = g.Key, Count = g.Count() }).ToList();
            
            return View();
        }

        public async Task<IActionResult> EmployeeManagement()
        {
            var dt = await _ado.ExecuteQueryAsync("sp_GetEmployees");
            var employees = MapEmployees(dt);
            return View(employees);
        }

        [HttpGet]
        public IActionResult CreateEmployee() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                var parameters = GetEmployeeParameters(employee);
                await _ado.ExecuteNonQueryAsync("sp_UpsertEmployee", parameters);
                TempData["Success"] = "Employee added successfully!";
                return RedirectToAction(nameof(EmployeeManagement));
            }
            return View(employee);
        }

        [HttpGet]
        public async Task<IActionResult> EditEmployee(int id)
        {
            var parameters = new[] { new SqlParameter("@Id", id) };
            var dt = await _ado.ExecuteQueryAsync("sp_GetEmployeeById", parameters);
            if (dt.Rows.Count == 0) return NotFound();
            
            var employee = MapEmployees(dt).First();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                var parameters = GetEmployeeParameters(employee);
                await _ado.ExecuteNonQueryAsync("sp_UpsertEmployee", parameters);
                TempData["Success"] = "Employee updated successfully!";
                return RedirectToAction(nameof(EmployeeManagement));
            }
            return View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var parameters = new[] { new SqlParameter("@Id", id) };
            await _ado.ExecuteNonQueryAsync("sp_DeleteEmployee", parameters);
            TempData["Success"] = "Employee deleted successfully!";
            return RedirectToAction(nameof(EmployeeManagement));
        }

        public async Task<IActionResult> ExportEmployees()
        {
            var dt = await _ado.ExecuteQueryAsync("sp_GetEmployees");
            var employees = MapEmployees(dt);
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("ID,Name,Email,Position,Department,Salary,JoiningDate");

            foreach (var emp in employees)
            {
                csv.AppendLine($"{emp.Id},{emp.FullName},{emp.Email},{emp.Position},{emp.Department},{emp.Salary},{emp.JoiningDate:yyyy-MM-dd}");
            }

            return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "Employees.csv");
        }

        public IActionResult Attendance() => View();
        public IActionResult Payroll() => View();

        private List<Employee> MapEmployees(DataTable dt)
        {
            var list = new List<Employee>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Employee
                {
                    Id = Convert.ToInt32(row["Id"]),
                    FullName = row["FullName"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Position = row["Position"].ToString()!,
                    Department = row["Department"].ToString()!,
                    Salary = Convert.ToDecimal(row["Salary"]),
                    JoiningDate = Convert.ToDateTime(row["JoiningDate"])
                });
            }
            return list;
        }

        private SqlParameter[] GetEmployeeParameters(Employee emp)
        {
            return new[]
            {
                new SqlParameter("@Id", emp.Id),
                new SqlParameter("@FullName", emp.FullName),
                new SqlParameter("@Email", emp.Email),
                new SqlParameter("@Position", emp.Position),
                new SqlParameter("@Department", emp.Department),
                new SqlParameter("@Salary", emp.Salary),
                new SqlParameter("@JoiningDate", emp.JoiningDate)
            };
        }
    }
}
