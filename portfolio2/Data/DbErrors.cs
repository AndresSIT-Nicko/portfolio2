using Npgsql;

namespace Portfolio.Data;

public static class DbErrors
{
    public static string Describe(PostgresException ex) => ex.SqlState switch
    {
        PostgresErrorCodes.ForeignKeyViolation =>
            $"Foreign key refused ({ex.ConstraintName}): the related record does not exist, or this record is still used by other records. Delete or change those first.",
        PostgresErrorCodes.UniqueViolation =>
            $"Duplicate value refused ({ex.ConstraintName}): that value already exists.",
        PostgresErrorCodes.CheckViolation =>
            $"Value refused by a database rule ({ex.ConstraintName}).",
        _ => "Database error: " + ex.MessageText
    };
}