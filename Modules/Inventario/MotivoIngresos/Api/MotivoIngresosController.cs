using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Repository;
using MotivoIngresoEntity = ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Validators;

namespace ChallengeBG.Modules.Inventario.MotivoIngresos.Api;

[ApiController]
[Route("api/[controller]")]
public class MotivoIngresosController : ControllerBase
{
    private readonly IMotivoIngresoRepository _repository;

    public MotivoIngresosController(IMotivoIngresoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var motivoIngresos = await _repository.GetAllAsync();
        var response = motivoIngresos.Select(c => new MotivoIngresoResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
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

        return Ok(new MotivoIngresoResponseDto
        {
            Id = categoria.Id,
            Name = categoria.Name,
            Description = categoria.Description,
            Code = categoria.Code
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMotivoIngresoDto dto)
    {
        var validator = new CreateMotivoIngresoValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var bodega = new MotivoIngresoEntity
        {
            Name = dto.Name,
            Description = dto.Description,
            Code = dto.Code
        };

        await _repository.AddAsync(bodega);
        return CreatedAtAction(nameof(GetById), new { id = bodega.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMotivoIngresoRequestDto dto)
    {
        var existingCategoria = await _repository.GetByIdAsync(id);
        if (existingCategoria == null)
            return NotFound();

        existingCategoria.Name = dto.Name;

        await _repository.UpdateAsync(existingCategoria);
        return NoContent();
    }
}