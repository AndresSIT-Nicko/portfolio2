using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class CourseRepository
{
    private readonly Db _db;
    public CourseRepository(Db db) => _db = db;

    private const string Cols = "course_id, code, title, year_taken, description";

    private static Course Map(NpgsqlDataReader r) => new()
    {
        CourseId = r.GetInt32(0),
        Code = r.GetString(1),
        Title = r.GetString(2),
        YearTaken = r.GetInt32(3),
        Description = r.IsDBNull(4) ? null : r.GetString(4)
    };

    public async Task<List<Course>> GetAllAsync()
    {
        var list = new List<Course>();
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand($"select {Cols} from portfolio.course order by year_taken, code", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public async Task<Course?> GetAsync(int id)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand($"select {Cols} from portfolio.course where course_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public async Task AddAsync(Course c)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "insert into portfolio.course (code, title, year_taken, description) values (@c, @t, @y, @d)", conn);
        cmd.Parameters.AddWithValue("c", c.Code);
        cmd.Parameters.AddWithValue("t", c.Title);
        cmd.Parameters.AddWithValue("y", c.YearTaken);
        cmd.Parameters.AddWithValue("d", (object?)c.Description ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> UpdateAsync(Course c)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "update portfolio.course set code=@c, title=@t, year_taken=@y, description=@d where course_id=@id", conn);
        cmd.Parameters.AddWithValue("c", c.Code);
        cmd.Parameters.AddWithValue("t", c.Title);
        cmd.Parameters.AddWithValue("y", c.YearTaken);
        cmd.Parameters.AddWithValue("d", (object?)c.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("id", c.CourseId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = _db.Create();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("delete from portfolio.course where course_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}