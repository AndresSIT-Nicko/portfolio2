using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Services;

namespace Portfolio.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly ProjectService _svc;
    private readonly ProjectRepository _projects;
    private readonly CourseRepository _courses;

    public ProjectsController(ProjectService svc, ProjectRepository projects, CourseRepository courses)
    {
        _svc = svc;
        _projects = projects;
        _courses = courses;
    }

    public async Task<IActionResult> Index() => View(await _projects.GetAllAsync());

    public async Task<IActionResult> Create()
    {
        await LoadCourses();
        return View(new Project());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Project p)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _svc.CreateAsync(p);
                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex)
            {
                ModelState.AddModelError("", DbErrors.Describe(ex) + " Nothing was saved.");
            }
        }
        await LoadCourses();
        return View(p);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _svc.GetAsync(id);
        if (p == null) return NotFound();
        await LoadCourses();
        return View(p);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Project p)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (!await _svc.UpdateAsync(p)) return NotFound();
                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex)
            {
                ModelState.AddModelError("", DbErrors.Describe(ex) + " Nothing was saved.");
            }
        }
        await LoadCourses();
        return View(p);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await _projects.DeleteAsync(id)) return NotFound();
            TempData["Ok"] = "Project deleted.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = DbErrors.Describe(ex);
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCourses()
    {
        var list = await _courses.GetAllAsync();
        ViewBag.Courses = new SelectList(
            list.Select(c => new { c.CourseId, Name = c.Code + " – " + c.Title }), "CourseId", "Name");
    }
}