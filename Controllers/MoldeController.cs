using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantillaExamenWeb2.Data;
using PlantillaExamenWeb2.DTOs;
using PlantillaExamenWeb2.Models;

namespace PlantillaExamenWeb2.Controllers;

// [EDITAR EN EXAMEN]: copia este controlador, renombra la clase, el DbSet y el DTO, y conserva el CRUD con borrado lógico.
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class MoldeController : ControllerBase
{
    private readonly AppDbContext _context;

    public MoldeController(AppDbContext context) => _context = context;

    // [EDITAR EN EXAMEN]: cambia _context.ProductosEjemplo por el DbSet de tu entidad.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var productos = await _context.ProductosEjemplo
            .AsNoTracking()
            .Where(p => p.State == State.Enable)
            .OrderBy(p => p.Id)
            .ToListAsync();

        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var producto = await _context.ProductosEjemplo
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.State == State.Enable);

        if (producto == null)
        {
            return NotFound(new { message = $"No existe un producto activo con Id {id}." });
        }

        return Ok(producto);
    }

    // [EDITAR EN EXAMEN]: cambia estas validaciones por las del enunciado (campos, rangos, duplicados y FK).
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductoEjemploDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Codigo) ||
            string.IsNullOrWhiteSpace(dto.Nombre))
        {
            return BadRequest(new { message = "El código y el nombre son obligatorios." });
        }

        if (dto.Precio <= 0)
        {
            return BadRequest(new { message = "El precio debe ser mayor a 0." });
        }

        if (dto.Stock < 0)
        {
            return BadRequest(new { message = "El stock no puede ser negativo." });
        }

        var codigo = dto.Codigo.Trim();

        bool codigoExiste = await _context.ProductosEjemplo
            .AnyAsync(p => p.Codigo == codigo);

        if (codigoExiste)
        {
            return BadRequest(new { message = $"Ya existe un producto con el código '{codigo}'." });
        }

        // [EDITAR EN EXAMEN]: valida aquí que la llave foránea exista y esté activa antes de guardar.

        var producto = new ProductoEjemplo
        {
            Codigo = codigo,
            Nombre = dto.Nombre.Trim(),
            Precio = dto.Precio,
            Stock = dto.Stock,
            State = State.Enable,
            Slug = codigo.ToLowerInvariant(),
            CreatedAt = DateTime.Now
        };

        _context.ProductosEjemplo.Add(producto);
        await _context.SaveChangesAsync();

        // [EDITAR EN EXAMEN]: si el profesor exige 201 Created, usa return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        return Ok(producto);
    }

    // [EDITAR EN EXAMEN]: aplica las mismas validaciones del POST antes de actualizar.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductoEjemploDto dto)
    {
        var producto = await _context.ProductosEjemplo
            .FirstOrDefaultAsync(p => p.Id == id && p.State == State.Enable);

        if (producto == null)
        {
            return NotFound(new { message = $"No existe un producto activo con Id {id}." });
        }

        if (string.IsNullOrWhiteSpace(dto.Codigo) ||
            string.IsNullOrWhiteSpace(dto.Nombre))
        {
            return BadRequest(new { message = "El código y el nombre son obligatorios." });
        }

        if (dto.Precio <= 0)
        {
            return BadRequest(new { message = "El precio debe ser mayor a 0." });
        }

        if (dto.Stock < 0)
        {
            return BadRequest(new { message = "El stock no puede ser negativo." });
        }

        var codigo = dto.Codigo.Trim();

        bool codigoExiste = await _context.ProductosEjemplo
            .AnyAsync(p => p.Codigo == codigo && p.Id != id);

        if (codigoExiste)
        {
            return BadRequest(new { message = $"Ya existe otro producto con el código '{codigo}'." });
        }

        producto.Codigo = codigo;
        producto.Nombre = dto.Nombre.Trim();
        producto.Precio = dto.Precio;
        producto.Stock = dto.Stock;
        producto.Slug = codigo.ToLowerInvariant();

        producto.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(producto);
    }

    // [EDITAR EN EXAMEN]: conserva el borrado lógico; solo cambia el DbSet y el mensaje.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var producto = await _context.ProductosEjemplo
            .FirstOrDefaultAsync(p => p.Id == id && p.State == State.Enable);

        if (producto == null)
        {
            return NotFound(new { message = $"No existe un producto activo con Id {id}." });
        }

        producto.State = State.Disable;
        producto.DeletedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(new { message = $"Producto con Id {id} deshabilitado correctamente." });
    }
}
