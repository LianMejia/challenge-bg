using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Repository;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Domain.Entity;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Validators;

namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Api;

[ApiController]
[Route("api/[controller]")]
public class CategoriaProductosController : ControllerBase
{
    private readonly ICategoriaProductoRepository _repository;

    public CategoriaProductosController(ICategoriaProductoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categorias = await _repository.GetAllAsync();
        var response = categorias.Select(c => new CategoriaProductoResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            State = c.State.HasValue ? (c.State.Value ? "Activo" : "Inactivo") : null,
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

        return Ok(new CategoriaProductoResponseDto
        {
            Id = categoria.Id,
            Name = categoria.Name,
            State = categoria.State.HasValue ? (categoria.State.Value ? "Activo" : "Inactivo") : null,
            Code = categoria.Code
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoriaProductoDto dto)
    {
        var validator = new CreateCategoriaProductoValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var categoria = new CategoriaProducto
        {
            Name = dto.Name,
            State = dto.State ?? true,
            Code = dto.Code
        };

        await _repository.AddAsync(categoria);
        return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoriaProductoRequestDto dto)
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