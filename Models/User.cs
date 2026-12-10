namespace PlantillaExamenWeb2.Models;

// [EDITAR EN EXAMEN]: agrega aquí los campos extra del enunciado (nombre, rol, teléfono) y actualiza RegisterDto, AuthController y la migración.
public class User : BaseEntity
{
    public int Id { get; set; }

    // [EDITAR EN EXAMEN]: si el login será por email, cambia LoginDto y la consulta de AuthController.
    public string Username { get; set; } = string.Empty;

    // [EDITAR EN EXAMEN]: si el enunciado no pide email, bórralo de User, RegisterDto y AuthController.
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

}
