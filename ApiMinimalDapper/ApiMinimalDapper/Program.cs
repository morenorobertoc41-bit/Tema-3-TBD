
using ApiMinimalDapper.Data;
using ApiMinimalDapper.Models;
using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Obtener la cadena de conexión
var connectionString = builder.Configuration
    .GetConnectionString("Postgres")
    ?? throw new InvalidOperationException(
        "No se encontró la conexión a PostgreSQL.");

// Crear la tabla si todavía no existe
await DatabaseInitializer.InitializeAsync(connectionString);

// Endpoint principal
app.MapGet("/", () =>
    "API Minimal con Dapper funcionando correctamente");


// =====================================
// GET - CONSULTAR TODOS LOS ESTUDIANTES
// =====================================

app.MapGet("/estudiantes", async () =>
{
    await using var conexion =
        new NpgsqlConnection(connectionString);

    var estudiantes =
        await conexion.QueryAsync<Estudiante>(
            "SELECT * FROM estudiantes ORDER BY id");

    return Results.Ok(estudiantes);
});


// =====================================
// GET POR ID - CONSULTAR UN ESTUDIANTE
// =====================================

app.MapGet("/estudiantes/{id:int}", async (int id) =>
{
    await using var conexion =
        new NpgsqlConnection(connectionString);

    var estudiante =
        await conexion.QueryFirstOrDefaultAsync<Estudiante>(
            "SELECT * FROM estudiantes WHERE id = @Id",
            new { Id = id });

    if (estudiante == null)
    {
        return Results.NotFound(
            new { mensaje = "Estudiante no encontrado" });
    }

    return Results.Ok(estudiante);
});


// =====================================
// POST - REGISTRAR UN ESTUDIANTE
// =====================================

app.MapPost("/estudiantes", async (Estudiante estudiante) =>
{
    await using var conexion =
        new NpgsqlConnection(connectionString);

    var sql = """
        INSERT INTO estudiantes
        (matricula, nombre, apellidos, carrera, correo)
        VALUES
        (@Matricula, @Nombre, @Apellidos, @Carrera, @Correo)
        RETURNING id;
        """;

    var id = await conexion.ExecuteScalarAsync<int>(
        sql, estudiante);

    estudiante.Id = id;

    return Results.Created(
        $"/estudiantes/{id}", estudiante);
});


// =====================================
// PUT - ACTUALIZAR UN ESTUDIANTE
// =====================================

app.MapPut("/estudiantes/{id:int}",
    async (int id, Estudiante estudiante) =>
    {
        await using var conexion =
            new NpgsqlConnection(connectionString);

        var sql = """
        UPDATE estudiantes
        SET matricula = @Matricula,
            nombre = @Nombre,
            apellidos = @Apellidos,
            carrera = @Carrera,
            correo = @Correo
        WHERE id = @Id;
        """;

        estudiante.Id = id;

        var filasAfectadas =
            await conexion.ExecuteAsync(sql, estudiante);

        if (filasAfectadas == 0)
        {
            return Results.NotFound(
                new { mensaje = "Estudiante no encontrado" });
        }

        return Results.Ok(
            new
            {
                mensaje = "Estudiante actualizado correctamente",
                estudiante
            });
    });


// =====================================
// DELETE - ELIMINAR UN ESTUDIANTE
// =====================================

app.MapDelete("/estudiantes/{id:int}", async (int id) =>
{
    await using var conexion =
        new NpgsqlConnection(connectionString);

    var sql =
        "DELETE FROM estudiantes WHERE id = @Id";

    var filasAfectadas =
        await conexion.ExecuteAsync(sql, new { Id = id });

    if (filasAfectadas == 0)
    {
        return Results.NotFound(
            new { mensaje = "Estudiante no encontrado" });
    }

    return Results.Ok(
        new { mensaje = "Estudiante eliminado correctamente" });
});


// Iniciar la API
app.Run();
