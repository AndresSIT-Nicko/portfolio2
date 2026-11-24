using Microsoft.AspNetCore.Mvc;
using Portfolio.Data;
using Portfolio.Services;

namespace Portfolio.Controllers;

public class HomeController : Controller
{
    private readonly CourseRepository _courses;
    private readonly ProjectRepository _projects;
    private readonly ProjectService _svc;

    public HomeController(CourseRepository courses, ProjectRepository projects, ProjectService svc)
    {
        _courses = courses;
        _projects = projects;
        _svc = svc;
    }

    public async Task<IActionResult> Index() => View(await _courses.GetAllAsync());

    public async Task<IActionResult> CourseDetails(int id)
    {
        var c = await _courses.GetAsync(id);
        if (c == null) return NotFound();
        c.Projects = await _projects.GetByCourseAsync(id);
        return View(c);
    }

    public async Task<IActionResult> ProjectDetails(int id)
    {
        var p = await _svc.GetAsync(id);
        if (p == null) return NotFound();
        return View(p);
    }

    public IActionResult Error() => View();

    public IActionResult Status(int code) => View(code);
}
