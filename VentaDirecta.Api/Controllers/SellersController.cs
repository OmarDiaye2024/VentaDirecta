using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentaDirecta.Api.Extensions;
using VentaDirecta.Api.Services;
using VentaDirecta.Application.Common;
using VentaDirecta.Application.DTOs;
using VentaDirecta.Application.Interfaces;
using VentaDirecta.Domain.Entities;

[ApiController]
[Route("api/sellers")]
public class SellersController : ControllerBase
{
    private readonly ISellerRepository _repository;
    private readonly RabbitMqPublisher _publisher;

    public SellersController(
        ISellerRepository repository,
        RabbitMqPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    // -------------------------
    // GET paginado + búsqueda
    // -------------------------
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] VentaDirecta.Api.DTOs.Request.SellerQueryParameters query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var size = query.PageSize < 1 ? 10 : query.PageSize;
        var skip = (page - 1) * size;

        var (items, total) = await _repository
            .SearchAsync(query.Search, skip, size);

        var response = new global::VentaDirecta.Application.DTOs.PagedResponse<SellerDto>
        {
            Page = page,
            PageSize = size,
            TotalCount = total,
            Items = items.Select(x => new SellerDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                Phone = x.Phone
            }).ToList()
        };

        return Ok(response);
    }

    // -------------------------
    // GET por id
    // -------------------------
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var seller = await _repository.GetByIdAsync(id);

        if (seller is null)
            return NotFound();

        return Ok(new SellerDto
        {
            Id = seller.Id,
            FullName = seller.FullName,
            Email = seller.Email,
            Phone = seller.Phone
        });
    }

    // -------------------------
    // POST crear seller
    // -------------------------
    [HttpPost]
    public async Task<IActionResult> Create(CreateSellerRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // 🔒 Solo bloquea si hay uno ACTIVO
        if (await _repository.ExistsByEmailAsync(request.Email))
            return BadRequest(new { error = "Seller with same email already exists" });

        var seller = new Seller(
            request.FullName,
            request.Email,
            request.Phone
        );

        await _repository.AddAsync(seller);
        await _repository.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = seller.Id }, null);
    }



    // -------------------------
    // PUT actualizar seller
    // -------------------------
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, global::VentaDirecta.Application.DTOs.UpdateSellerRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var seller = await _repository.GetByIdAsync(id);
        if (seller is null) return NotFound();

        if (!string.Equals(seller.Email, request.Email, StringComparison.OrdinalIgnoreCase)
            && await _repository.ExistsByEmailAsync(request.Email))
        {
            return BadRequest(new { error = "Seller with same email already exists" });
        }

        seller.Update(request.FullName, request.Email, request.Phone);

        try
        {
            await _repository.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException dbEx) when (dbEx.InnerException != null && dbEx.InnerException.Message.Contains("IX_Sellers_Email"))
        {
            return BadRequest(new { error = "Seller with same email already exists (db constraint)" });
        }
        catch (Exception ex)
        {
            var result = Result.Failure($"Error updating seller: {ex.Message}");
            return result.ToActionResult(this);
        }
    }

    // -------------------------
    // DELETE lógico
    // -------------------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var seller = await _repository.GetByIdAsync(id);

        if (seller is null)
            return NotFound();

        seller.Deactivate();

        try
        {
            await _repository.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            var result = Result.Failure($"Error deactivating seller: {ex.Message}");
            return result.ToActionResult(this);
        }
    }

    // -------------------------
    // POST bulk upload (Excel)
    // -------------------------
    [HttpPost("bulk-upload")]
    public async Task<IActionResult> BulkUpload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is required");

        using var stream = file.OpenReadStream();
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet(1);

        foreach (var row in worksheet.RowsUsed().Skip(1))
        {
            var message = new SellerImportMessage
            {
                FullName = row.Cell(1).GetString(),
                Email = row.Cell(2).GetString(),
                Phone = row.Cell(3).GetString()
            };

            _publisher.Publish(message);
        }

        return Accepted();
    }
}
