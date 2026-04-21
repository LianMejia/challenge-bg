using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Repository;
using UbicacionProductoEntity = ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity.UbicacionProducto;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Validators;

namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Api;

[ApiController]
[Route("api/[controller]")]
public class UbicacionProductosController : ControllerBase
{
    private readonly IUbicacionProductoRepository _repository;

    public UbicacionProductosController(IUbicacionProductoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ubicacionProducto = await _repository.GetAllAsync();
        var response = ubicacionProducto.Select(c => new UbicacionProductoResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            State = c.State.HasValue ? (c.State.Value ? "Activo" : "Inactivo") : null,
            Code = c.Code,
            BodegaId = c.BodegaId
        });
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ubicacionProducto = await _repository.GetByIdAsync(id);
        if (ubicacionProducto == null)
            return NotFound();

        return Ok(new UbicacionProductoResponseDto
        {
            Id = ubicacionProducto.Id,
            Name = ubicacionProducto.Name,
            State = ubicacionProducto.State.HasValue ? (ubicacionProducto.State.Value ? "Activo" : "Inactivo") : null,
            Code = ubicacionProducto.Code,
            BodegaId = ubicacionProducto.BodegaId
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUbicacionProductoDto dto)
    {
        var validator = new CreateUbicacionProductoValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var ubicacionProducto = new UbicacionProductoEntity
        {
            Name = dto.Name,
            State = dto.State ?? true,
            Code = dto.Code,
            BodegaId = dto.BodegaId,
        };

        await _repository.AddAsync(ubicacionProducto);
        return CreatedAtAction(nameof(GetById), new { id = ubicacionProducto.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUbicacionProductoRequestDto dto)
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