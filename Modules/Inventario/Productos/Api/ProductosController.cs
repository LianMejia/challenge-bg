using Microsoft.AspNetCore.Mvc;
using ChallengeBG.Modules.Inventario.Productos.Domain.Repository;
using ProductoEntity = ChallengeBG.Modules.Inventario.Productos.Domain.Entity.Producto;
using ChallengeBG.Modules.Inventario.Productos.Validators;

namespace ChallengeBG.Modules.Inventario.Productos.Api;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoRepository _repository;

    public ProductosController(IProductoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ubicacionProducto = await _repository.GetAllAsync();
        var response = ubicacionProducto.Select(c => new ProductoResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Descripcion = c.Descripcion,
            State = c.State.HasValue ? (c.State.Value ? "Activo" : "Inactivo") : null,
            Code = c.Code,
            Stock = c.Stock,
            RequiereLote = c.RequiereLote,
            CategoriaProductoId = c.CategoriaProductoId
        });
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var producto = await _repository.GetByIdAsync(id);
        if (producto == null)
            return NotFound();

        return Ok(new ProductoResponseDto
        {
            Id = producto.Id,
            Name = producto.Name,
            State = producto.State.HasValue ? (producto.State.Value ? "Activo" : "Inactivo") : null,
            Code = producto.Code,
            Stock = producto.Stock,
            RequiereLote = producto.RequiereLote,
            CategoriaProductoId = producto.CategoriaProductoId
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductoDto dto)
    {
        var validator = new CreateProductoValidator();
        var validationResult = await validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var ubicacionProducto = new ProductoEntity
        {
            Name = dto.Name,
            Descripcion = dto.Descripcion,
            State = dto.State ?? true,
            Code = dto.Code,
            Stock = dto.Stock,
            RequiereLote = dto.RequiereLote,
            CategoriaProductoId = dto.CategoriaProductoId,
        };

        await _repository.AddAsync(ubicacionProducto);
        return CreatedAtAction(nameof(GetById), new { id = ubicacionProducto.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductoRequestDto dto)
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