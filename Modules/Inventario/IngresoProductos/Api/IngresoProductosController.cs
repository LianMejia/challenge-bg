using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Repository;
using IngresoProductoEntity = ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto;
using ChallengeBG.Modules.Inventario.IngresoProductos.Validators;

namespace ChallengeBG.Modules.Inventario.IngresoProductos.Api;

[ApiController]
[Route("api/[controller]")]
public class IngresoProductosController : ControllerBase
{
    private readonly IIngresoProductoRepository _repository;

    public IngresoProductosController(IIngresoProductoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ingresoProductos = await _repository.GetAllAsync();
        var response = ingresoProductos.Select(c => new IngresoProductoResponseDto
        {
            Id = c.Id,
            Observation = c.Observation,
            State = c.State.HasValue ? (c.State.Value ? "Activo" : "Inactivo") : null,
            UbicacionId = c.UbicacionId,
            BodegaId = c.BodegaId,
            ProductoId = c.ProductoId,
        });
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ingresoProducto = await _repository.GetByIdAsync(id);
        if (ingresoProducto == null)
            return NotFound();

        return Ok(new IngresoProductoResponseDto
        {
            Id = ingresoProducto.Id,
            Observation = ingresoProducto.Observation,
            State = ingresoProducto.State.HasValue ? (ingresoProducto.State.Value ? "Activo" : "Inactivo") : null,
            UbicacionId = ingresoProducto.UbicacionId,
            BodegaId = ingresoProducto.BodegaId,
            ProductoId = ingresoProducto.ProductoId,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIngresoProductoDto dto)
    {
        var validator = new CreateIngresoProductoValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var ingresoProducto = new IngresoProductoEntity
        {
            Observation = dto.Observation,
            State = dto.State ?? true,
            UbicacionId = dto.UbicacionId,
            BodegaId = dto.BodegaId,
            ProductoId = dto.ProductoId,
        };

        await _repository.AddAsync(ingresoProducto);
        return CreatedAtAction(nameof(GetById), new { id = ingresoProducto.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateIngresoProductoRequestDto dto)
    {
        var ingresoProducto = await _repository.GetByIdAsync(id);
        if (ingresoProducto == null)
            return NotFound();

        ingresoProducto.Observation = dto.Observation;

        await _repository.UpdateAsync(ingresoProducto);
        return NoContent();
    }
}