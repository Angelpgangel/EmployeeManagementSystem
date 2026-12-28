using EmployeeManager.Web.Data;
using EmployeeManager.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManager.Web.Controllers;

public class EmployeesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = db.Employees.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.FullName.Contains(search) || e.Department.Contains(search));

        ViewData["Search"] = search;
        return View(await query.OrderBy(e => e.FullName).ToListAsync());
    }

    public async Task<IActionResult> Details(int id) => await ShowEmployee(id);

    public IActionResult Create() => View(new Employee());

    [HttpPost]
    public async Task<IActionResult> Create(
        [Bind("FullName,Email,Phone,Department,JoiningDate")] Employee employee)
    {
        await CheckEmailAsync(employee);
        if (!ModelState.IsValid) return View(employee);

        db.Add(employee);
        await db.SaveChangesAsync();
        TempData["Message"] = "Employee added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id) => await ShowEmployee(id);

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, [Bind("Id,FullName,Email,Phone,Department,JoiningDate")] Employee employee)
    {
        if (id != employee.Id) return BadRequest();
        if (!await db.Employees.AnyAsync(e => e.Id == id)) return NotFound();

        await CheckEmailAsync(employee);
        if (!ModelState.IsValid) return View(employee);

        db.Update(employee);
        await db.SaveChangesAsync();
        TempData["Message"] = "Changes saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id) => await ShowEmployee(id);

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var employee = await db.Employees.FindAsync(id);
        if (employee is null) return NotFound();

        db.Remove(employee);
        await db.SaveChangesAsync();
        TempData["Message"] = "Employee deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowEmployee(int id)
    {
        var employee = await db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        return employee is null ? NotFound() : View(employee);
    }

    private async Task CheckEmailAsync(Employee employee)
    {
        if (await db.Employees.AnyAsync(e => e.Email == employee.Email && e.Id != employee.Id))
            ModelState.AddModelError(nameof(Employee.Email), "This email is already in use.");
    }
}
