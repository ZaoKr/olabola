namespace PlantillaExamenWeb2.Models;

// [EDITAR EN EXAMEN]: normalmente NO se toca; agrega campos de auditoría solo si el enunciado lo pide.
public abstract class BaseEntity
{
    public State State { get; set; } = State.Enable;

    public string? Slug { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }
}
