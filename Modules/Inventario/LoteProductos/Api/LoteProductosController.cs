using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.LoteProductos.Domain.Repository;
using ProductoEntity = ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity.LoteProducto;
using ChallengeBG.Modules.Inventario.LoteProductos.Validators;

namespace ChallengeBG.Modules.Inventario.LoteProductos.Api;

[ApiController]
[Route("api/[controller]")]
public class LoteProductosController : ControllerBase
{
    private readonly ILoteProductoRepository _repository;

    public LoteProductosController(ILoteProductoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ubicacionProducto = await _repository.GetAllAsync();
        var response = ubicacionProducto.Select(c => new LoteProductoResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Descripcion = c.Descripcion,
            Precio = c.Precio,
            State = c.State.HasValue ? (c.State.Value ? "Activo" : "Inactivo") : null,
            Code = c.Code,
            ProductoId = c.ProductoId,
            ProveedorId = c.ProveedorId
        });
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var producto = await _repository.GetByIdAsync(id);
        if (producto == null)
            return NotFound();

        return Ok(new LoteProductoResponseDto
        {
            Id = producto.Id,
            Name = producto.Name,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            State = producto.State.HasValue ? (producto.State.Value ? "Activo" : "Inactivo") : null,
            Code = producto.Code,
            ProductoId = producto.ProductoId,
            ProveedorId = producto.ProveedorId,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLoteProductoDto dto)
    {
        var validator = new CreateLoteProductoValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var ubicacionProducto = new ProductoEntity
        {
            Name = dto.Name,
            Descripcion = dto.Descripcion,
            State = dto.State ?? true,
            Code = dto.Code,
            ProductoId = dto.ProductoId,
            ProveedorId = dto.ProveedorId
        };

        await _repository.AddAsync(ubicacionProducto);
        return CreatedAtAction(nameof(GetById), new { id = ubicacionProducto.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLoteProductoRequestDto dto)
    {
        var existingCategoria = await _repository.GetByIdAsync(id);
        if (existingCategoria == null)
            return NotFound();

        existingCategoria.Name = dto.Name;
        if (dto.State.HasValue)
            existingCategoria.State = dto.State.Value;

        await _repository.UpdateAsync(existingCategoria);
        return NoContent();
    }
}