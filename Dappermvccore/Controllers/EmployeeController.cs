using Dappermvccore.Models;
using Microsoft.AspNetCore.Mvc;

public class EmployeeController : Controller
{
    private readonly EmployeeRepository _repo;

    public EmployeeController(EmployeeRepository repo)
    {
        _repo = repo;
    }

    // READ (List)
    public async Task<IActionResult> Index()
    {
        var data = await _repo.GetAllAsync();
        return View(data);
    }

    // CREATE (GET)
    public IActionResult Create()
    {
        return View();
    }

    // CREATE (POST)
    [HttpPost]
    public async Task<IActionResult> Create(Employee emp)
    {
        if (ModelState.IsValid)
        {
            await _repo.AddAsync(emp);
            return RedirectToAction("Index");
        }
        return View(emp);
    }

    // EDIT (GET)
    public async Task<IActionResult> Edit(int id)
    {
        var emp = await _repo.GetByIdAsync(id);
        return View(emp);
    }

    // EDIT (POST)
    [HttpPost]
    public async Task<IActionResult> Edit(Employee emp)
    {
        if (ModelState.IsValid)
        {
            await _repo.UpdateAsync(emp);
            return RedirectToAction("Index");
        }
        return View(emp);
    }

    // DELETE (GET)
    public async Task<IActionResult> Delete(int id)
    {
        var emp = await _repo.GetByIdAsync(id);
        return View(emp);
    }

    // DELETE (POST)
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _repo.DeleteAsync(id);
        return RedirectToAction("Index");
    }

    // DETAILS
    public async Task<IActionResult> Details(int id)
    {
        var emp = await _repo.GetByIdAsync(id);
        return View(emp);
    }
}