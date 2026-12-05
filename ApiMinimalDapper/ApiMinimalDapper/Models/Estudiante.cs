
namespace ApiMinimalDapper.Models;

public class Estudiante
{
    public int Id { get; set; }

    public string Matricula { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string Apellidos { get; set; } = "";

    public string Carrera { get; set; } = "";

    public string Correo { get; set; } = "";
}
