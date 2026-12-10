namespace PlantillaExamenWeb2.DTOs;

// [EDITAR EN EXAMEN]: agrega aquí los campos extra del registro y actualiza User y AuthController.
public class RegisterDto
{
    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

// [EDITAR EN EXAMEN]: si el login es por email, cambia Username por Email aquí y en AuthController.
public class LoginDto
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
