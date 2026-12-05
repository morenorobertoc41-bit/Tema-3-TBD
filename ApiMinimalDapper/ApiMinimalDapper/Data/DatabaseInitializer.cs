
using Dapper;
using Npgsql;

namespace ApiMinimalDapper.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        string connectionString)
    {
        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync();

        string sql = """
            CREATE TABLE IF NOT EXISTS estudiantes (
                id SERIAL PRIMARY KEY,
                matricula VARCHAR(20) UNIQUE NOT NULL,
                nombre VARCHAR(100) NOT NULL,
                apellidos VARCHAR(100) NOT NULL,
                carrera VARCHAR(150) NOT NULL,
                correo VARCHAR(150) UNIQUE NOT NULL
            );
            """;

        await connection.ExecuteAsync(sql);
    }
}
