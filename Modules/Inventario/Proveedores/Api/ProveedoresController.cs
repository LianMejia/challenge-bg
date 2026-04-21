using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.Proveedores.Domain.Repository;
using ProveedorEntity = ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor;
using ChallengeBG.Modules.Inventario.Proveedores.Validators;

namespace ChallengeBG.Modules.Inventario.Proveedores.Api;

[ApiController]
[Route("api/[controller]")]
public class ProveedoresController : ControllerBase
{
    private readonly IProveedorRepository _repository;

    public ProveedoresController(IProveedorRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var proveedores = await _repository.GetAllAsync();
        var response = proveedores.Select(c => new ProveedorResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            State = c.State.HasValue ? (c.State.Value ? "Activo" : "Inactivo") : null,
            Descripcion = c.Descripcion,
            Code = c.Code
        });
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria == null)
            return NotFound();

        return Ok(new ProveedorResponseDto
        {
            Id = categoria.Id,
            Name = categoria.Name,
            State = categoria.State.HasValue ? (categoria.State.Value ? "Activo" : "Inactivo") : null,
            Descripcion = categoria.Descripcion,
            Code = categoria.Code
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProveedorDto dto)
    {
        var validator = new CreateProveedorValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var proveedor = new ProveedorEntity
        {
            Name = dto.Name,
            State = dto.State ?? true,
            Descripcion = dto.Descripcion,
            Code = dto.Code
        };

        await _repository.AddAsync(proveedor);
        return CreatedAtAction(nameof(GetById), new { id = proveedor.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProveedorRequestDto dto)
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