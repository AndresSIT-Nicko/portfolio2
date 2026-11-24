using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

[Authorize]
public class CoursesController : Controller
{
    private readonly CourseRepository _repo;
    public CoursesController(CourseRepository repo) => _repo = repo;

    public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());

    public IActionResult Create() => View(new Course());

    [HttpPost]
    public async Task<IActionResult> Create(Course c)
    {
        if (!ModelState.IsValid) return View(c);
        try
        {
            await _repo.AddAsync(c);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
        }
        return View(c);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = await _repo.GetAsync(id);
        if (c == null) return NotFound();
        return View(c);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Course c)
    {
        if (!ModelState.IsValid) return View(c);
        try
        {
            if (!await _repo.UpdateAsync(c)) return NotFound();
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
        }
        return View(c);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await _repo.DeleteAsync(id)) return NotFound();
            TempData["Ok"] = "Course deleted.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = DbErrors.Describe(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}