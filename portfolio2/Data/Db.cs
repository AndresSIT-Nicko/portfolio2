using Npgsql;

namespace Portfolio.Data;

public class Db
{
    private readonly string _cs;

    public Db(IConfiguration config)
    {
        _cs = config.GetConnectionString("portfolio2")
              ?? throw new InvalidOperationException("Missing connection string 'portfolio2' (user secrets).");
    }

    public NpgsqlConnection Create() => new NpgsqlConnection(_cs);
}