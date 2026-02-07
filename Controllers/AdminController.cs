using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EMS.Data;
using EMS.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AdoHelper _ado;

        public AdminController(AdoHelper ado)
        {
            _ado = ado;
        }

        public async Task<IActionResult> Dashboard()
        {
            var empDt = await _ado.ExecuteQueryAsync("sp_GetEmployees");
            var employees = MapEmployees(empDt);
            
            ViewBag.TotalEmployees = employees.Count;
            ViewBag.TotalHR = (await _ado.ExecuteQueryAsync("sp_GetHRUsers")).Rows.Count;
            ViewBag.TotalMessages = Convert.ToInt32(await _ado.ExecuteScalarAsync("SELECT COUNT(*) FROM ContactMessages", isStoredProcedure: false)); 
            
            // Analytics
            ViewBag.DeptData = employees.GroupBy(e => e.Department)
                                      .Select(g => new { Name = g.Key, Count = g.Count() }).ToList();

            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            ViewBag.GrowthData = employees.Where(e => e.JoiningDate >= sixMonthsAgo)
                                         .GroupBy(e => e.JoiningDate.ToString("MMM"))
                                         .Select(g => new { Month = g.Key, Count = g.Count() }).ToList();

            var msgDt = await _ado.ExecuteQueryAsync("sp_GetRecentMessages", new[] { new SqlParameter("@Count", 5) });
            var recentMessages = MapMessages(msgDt);

            return View(recentMessages);
        }

        public async Task<IActionResult> UserManagement()
        {
            var dt = await _ado.ExecuteQueryAsync("SELECT * FROM AppUsers", isStoredProcedure: false); 
            var users = MapUsers(dt);
            return View(users);
        }

        [HttpGet]
        public IActionResult CreateHR() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHR(AppUser user)
        {
            user.Role = "HR";
            if (ModelState.IsValid)
            {
                var parameters = new[]
                {
                    new SqlParameter("@Username", user.Username),
                    new SqlParameter("@Password", user.Password),
                    new SqlParameter("@FullName", user.FullName),
                    new SqlParameter("@Role", "HR")
                };
                await _ado.ExecuteNonQueryAsync("INSERT INTO AppUsers (Username, Password, FullName, Role) VALUES (@Username, @Password, @FullName, @Role)", parameters, isStoredProcedure: false);
                TempData["Success"] = "HR User created successfully!";
                return RedirectToAction(nameof(UserManagement));
            }
            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var dt = await _ado.ExecuteQueryAsync("SELECT * FROM AppUsers WHERE Id = @Id", new[] { new SqlParameter("@Id", id) }, isStoredProcedure: false);
            if (dt.Rows.Count == 0) return NotFound();
            return View(MapUsers(dt).First());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AppUser user)
        {
            if (ModelState.IsValid)
            {
                var parameters = new[]
                {
                    new SqlParameter("@Id", user.Id),
                    new SqlParameter("@Username", user.Username),
                    new SqlParameter("@Password", user.Password),
                    new SqlParameter("@FullName", user.FullName),
                    new SqlParameter("@Role", user.Role)
                };
                await _ado.ExecuteNonQueryAsync("UPDATE AppUsers SET Username=@Username, Password=@Password, FullName=@FullName, Role=@Role WHERE Id=@Id", parameters, isStoredProcedure: false);
                TempData["Success"] = "User updated successfully!";
                return RedirectToAction(nameof(UserManagement));
            }
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _ado.ExecuteNonQueryAsync("DELETE FROM AppUsers WHERE Id = @Id AND Role != 'Admin'", new[] { new SqlParameter("@Id", id) }, isStoredProcedure: false);
            TempData["Success"] = "User deleted successfully!";
            return RedirectToAction(nameof(UserManagement));
        }

        public async Task<IActionResult> EmployeeManagement()
        {
            var dt = await _ado.ExecuteQueryAsync("sp_GetEmployees");
            return View(MapEmployees(dt));
        }

        [HttpGet]
        public async Task<IActionResult> EditEmployee(int id)
        {
            var dt = await _ado.ExecuteQueryAsync("sp_GetEmployeeById", new[] { new SqlParameter("@Id", id) });
            if (dt.Rows.Count == 0) return NotFound();
            return View(MapEmployees(dt).First());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee(Employee emp)
        {
            if (ModelState.IsValid)
            {
                await _ado.ExecuteNonQueryAsync("sp_UpsertEmployee", GetEmployeeParameters(emp));
                TempData["Success"] = "Employee updated successfully!";
                return RedirectToAction(nameof(EmployeeManagement));
            }
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            await _ado.ExecuteNonQueryAsync("sp_DeleteEmployee", new[] { new SqlParameter("@Id", id) });
            TempData["Success"] = "Employee deleted successfully!";
            return RedirectToAction(nameof(EmployeeManagement));
        }

        public async Task<IActionResult> SystemAudit()
        {
            var dt = await _ado.ExecuteQueryAsync("SELECT TOP 5 * FROM Employees ORDER BY JoiningDate DESC", isStoredProcedure: false);
            return View(MapEmployees(dt));
        }

        public async Task<IActionResult> GrowthMetrics()
        {
            var dt = await _ado.ExecuteQueryAsync("sp_GetEmployees");
            var employees = MapEmployees(dt);
            ViewBag.AvgSalary = employees.Any() ? employees.Average(e => e.Salary) : 0;
            return View(employees);
        }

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

        private List<AppUser> MapUsers(DataTable dt)
        {
            var list = new List<AppUser>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AppUser
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Username = row["Username"].ToString()!,
                    Password = row["Password"].ToString()!,
                    FullName = row["FullName"].ToString()!,
                    Role = row["Role"].ToString()!
                });
            }
            return list;
        }

        private List<ContactMessage> MapMessages(DataTable dt)
        {
            var list = new List<ContactMessage>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ContactMessage
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Name = row["Name"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Subject = row["Subject"].ToString()!,
                    Message = row["Message"].ToString()!,
                    SubmittedAt = Convert.ToDateTime(row["SubmittedAt"])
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
