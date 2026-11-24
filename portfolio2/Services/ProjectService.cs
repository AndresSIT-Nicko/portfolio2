using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public class ProjectService
{
    private readonly Db _db;
    private readonly ProjectRepository _projects;
    private readonly ProjectImageRepository _images;

    public ProjectService(Db db, ProjectRepository projects, ProjectImageRepository images)
    {
        _db = db;
        _projects = projects;
        _images = images;
    }

    private static List<string> Urls(string? text) =>
        (text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    // Project with its images loaded (and ImagesText filled for the edit form)
    public async Task<Project?> GetAsync(int id)
    {
        var p = await _projects.GetAsync(id);
        if (p == null) return null;
        p.Images = await _images.GetByProjectAsync(id);
        p.ImagesText = string.Join("\n", p.Images.Select(i => i.ImageUrl));
        return p;
    }

    // Project + all its images, or nothing
    public async Task CreateAsync(Project p)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            var id = await _projects.AddAsync(p, conn, tx);
            foreach (var url in Urls(p.ImagesText))
                await _images.AddAsync(id, url, conn, tx);
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // Project update + replacing its images, or nothing. Returns false if the id does not exist.
    public async Task<bool> UpdateAsync(Project p)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            if (!await _projects.UpdateAsync(p, conn, tx))
            {
                await tx.RollbackAsync();
                return false;
            }
            await _images.DeleteByProjectAsync(p.ProjectId, conn, tx);
            foreach (var url in Urls(p.ImagesText))
                await _images.AddAsync(p.ProjectId, url, conn, tx);
            await tx.CommitAsync();
            return true;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}