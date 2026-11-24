using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectRepository
{
    private readonly Db _db;
    public ProjectRepository(Db db) => _db = db;

    private const string Select = @"select p.project_id, p.course_id, p.title, p.description, p.video_url, c.code, c.title
                                    from portfolio.project p
                                    join portfolio.course c on c.course_id = p.course_id ";

    private static Project Map(NpgsqlDataReader r) => new()
    {
        ProjectId = r.GetInt32(0),
        CourseId = r.GetInt32(1),
        Title = r.GetString(2),
        Description = r.IsDBNull(3) ? null : r.GetString(3),
        VideoUrl = r.IsDBNull(4) ? null : r.GetString(4),
        CourseCode = r.GetString(5),
        CourseTitle = r.GetString(6)
    };

    public async Task<List<Project>> GetAllAsync()
    {
        var list = new List<Project>();
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + "order by c.code, p.title", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public async Task<List<Project>> GetByCourseAsync(int courseId)
    {
        var list = new List<Project>();
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + "where p.course_id = @c order by p.title", conn);
        cmd.Parameters.AddWithValue("c", courseId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public async Task<Project?> GetAsync(int id)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + "where p.project_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    // The next two run inside a transaction opened by ProjectService
    public async Task<int> AddAsync(Project p, NpgsqlConnection conn, NpgsqlTransaction tx)
    {
        await using var cmd = new NpgsqlCommand(
            @"insert into portfolio.project (course_id, title, description, video_url)
              values (@c, @t, @d, @v) returning project_id", conn, tx);
        cmd.Parameters.AddWithValue("c", p.CourseId);
        cmd.Parameters.AddWithValue("t", p.Title);
        cmd.Parameters.AddWithValue("d", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("v", (object?)p.VideoUrl ?? DBNull.Value);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(Project p, NpgsqlConnection conn, NpgsqlTransaction tx)
    {
        await using var cmd = new NpgsqlCommand(
            @"update portfolio.project set course_id=@c, title=@t, description=@d, video_url=@v
              where project_id=@id", conn, tx);
        cmd.Parameters.AddWithValue("c", p.CourseId);
        cmd.Parameters.AddWithValue("t", p.Title);
        cmd.Parameters.AddWithValue("d", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("v", (object?)p.VideoUrl ?? DBNull.Value);
        cmd.Parameters.AddWithValue("id", p.ProjectId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("delete from portfolio.project where project_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}