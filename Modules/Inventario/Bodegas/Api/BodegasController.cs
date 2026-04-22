using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.Bodegas.Domain.Repository;
using BodegaEntity = ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega;
using ChallengeBG.Modules.Inventario.Bodegas.Validators;

namespace ChallengeBG.Modules.Inventario.Bodegas.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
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
            Uuid = c.Uuid,
            Name = c.Name,
            Direction = c.Direction,
            State = c.State.HasValue ? (c.State.Value ? "Activo" : "Inactivo") : null,
            Code = c.Code
        });
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var bodega = await _repository.GetByIdAsync(id);
        if (bodega == null)
            return NotFound();

        return Ok(new BodegaResponseDto
        {
            Id = bodega.Id,
            Name = bodega.Name,
            Direction = bodega.Direction,
            State = bodega.State.HasValue ? (bodega.State.Value ? "Activo" : "Inactivo") : null,
            Code = bodega.Code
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
            Direction = dto.Direction,
            State = dto.State ?? true,
            Code = dto.Code
        };

        await _repository.AddAsync(bodega);
        return CreatedAtAction(nameof(GetById), new { id = bodega.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBodegaRequestDto dto)
    {
        var existingBodega = await _repository.GetByIdAsync(id);
        if (existingBodega == null)
            return NotFound();

        existingBodega.Name = dto.Name;
        existingBodega.Direction = dto.Direction;
        if (dto.State.HasValue)
            existingBodega.State = dto.State.Value;

        await _repository.UpdateAsync(existingBodega);
        return NoContent();
    }
}