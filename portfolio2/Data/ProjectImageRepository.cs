using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectImageRepository
{
    private readonly Db _db;
    public ProjectImageRepository(Db db) => _db = db;

    public async Task<List<ProjectImage>> GetByProjectAsync(int projectId)
    {
        var list = new List<ProjectImage>();
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "select image_id, project_id, image_url from portfolio.project_image where project_id = @p order by image_id", conn);
        cmd.Parameters.AddWithValue("p", projectId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new ProjectImage { ImageId = r.GetInt32(0), ProjectId = r.GetInt32(1), ImageUrl = r.GetString(2) });
        return list;
    }

    // Both run inside a transaction opened by ProjectService
    public async Task AddAsync(int projectId, string url, NpgsqlConnection conn, NpgsqlTransaction tx)
    {
        await using var cmd = new NpgsqlCommand(
            "insert into portfolio.project_image (project_id, image_url) values (@p, @u)", conn, tx);
        cmd.Parameters.AddWithValue("p", projectId);
        cmd.Parameters.AddWithValue("u", url);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteByProjectAsync(int projectId, NpgsqlConnection conn, NpgsqlTransaction tx)
    {
        await using var cmd = new NpgsqlCommand(
            "delete from portfolio.project_image where project_id = @p", conn, tx);
        cmd.Parameters.AddWithValue("p", projectId);
        await cmd.ExecuteNonQueryAsync();
    }
}