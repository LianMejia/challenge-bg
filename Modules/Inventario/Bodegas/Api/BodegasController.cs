using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.Bodegas.Domain.Repository;
using BodegaEntity = ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega;
using ChallengeBG.Modules.Inventario.Bodegas.Validators;

namespace ChallengeBG.Modules.Inventario.Bodegas.Api;

[ApiController]
[Route("api/[controller]")]
public class BodegasController : ControllerBase
{
    private readonly IBodegaRepository _repository;

    public BodegasController(IBodegaRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var bodegas = await _repository.GetAllAsync();
        var response = bodegas.Select(c => new BodegaResponseDto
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

        return Ok(new BodegaResponseDto
        {
            Id = categoria.Id,
            Name = categoria.Name,
            State = categoria.State.HasValue ? (categoria.State.Value ? "Activo" : "Inactivo") : null,
            Code = categoria.Code
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBodegaDto dto)
    {
        var validator = new CreateBodegaValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var bodega = new BodegaEntity
        {
            Name = dto.Name,
            State = dto.State ?? true,
            Direction = dto.Direction,
            Code = dto.Code
        };

        await _repository.AddAsync(bodega);
        return CreatedAtAction(nameof(GetById), new { id = bodega.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBodegaRequestDto dto)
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