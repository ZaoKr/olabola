namespace PlantillaExamenWeb2.DTOs;

// [EDITAR EN EXAMEN]: copia este DTO, renómbralo y cambia las propiedades; no incluyas Id ni fechas de auditoría.
public class ProductoEjemploDto
{
    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public int Stock { get; set; }
}
