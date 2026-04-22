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
        var proveedor = await _repository.GetByIdAsync(id);
        if (proveedor == null)
            return NotFound();

        return Ok(new ProveedorResponseDto
        {
            Id = proveedor.Id,
            Name = proveedor.Name,
            State = proveedor.State.HasValue ? (proveedor.State.Value ? "Activo" : "Inactivo") : null,
            Descripcion = proveedor.Descripcion,
            Code = proveedor.Code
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
        var proveedor = await _repository.GetByIdAsync(id);
        if (proveedor == null)
            return NotFound();

        proveedor.Name = dto.Name;
        proveedor.Descripcion = dto.Descripcion;
        if (dto.State.HasValue)
            proveedor.State = dto.State.Value;

        await _repository.UpdateAsync(proveedor);
        return NoContent();
    }
}