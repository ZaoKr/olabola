namespace PlantillaExamenWeb2.Models;

// [EDITAR EN EXAMEN]: reemplaza Codigo/Nombre/Precio/Stock por los campos exactos del enunciado y crea la migración.
public class ProductoEjemplo : BaseEntity
{
    public int Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public int Stock { get; set; }
}
