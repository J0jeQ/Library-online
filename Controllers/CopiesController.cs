using LibraryOnline.Data;
using LibraryOnline.DTO;
using LibraryOnline.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryOnline.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly LibraryContext _ctx;

    public CopiesController(LibraryContext ctx)
    {
        _ctx = ctx;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var copies = await _ctx.Copies.ToListAsync();
        var dtos = copies.Select(c => new CopyDto
        {
            Id = c.Id,
            BookId = c.BookId
        }).ToList();
        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var copy = await _ctx.Copies.FindAsync(id);
        if (copy == null) return NotFound();
        
        var dto = new CopyDto
        {
            Id = copy.Id,
            BookId = copy.BookId
        };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CopyCreateDto dto)
    {
        var book = await _ctx.Books.FindAsync(dto.BookId);
        if (book == null) return BadRequest("Book not found");
        
        var copy = new Copy { BookId = dto.BookId };
        _ctx.Copies.Add(copy);
        await _ctx.SaveChangesAsync();
        
        var responseDto = new CopyDto
        {
            Id = copy.Id,
            BookId = copy.BookId
        };
        
        return CreatedAtAction(nameof(Get), new { id = copy.Id }, responseDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CopyCreateDto dto)
    {
        var copy = await _ctx.Copies.FindAsync(id);
        if (copy == null) return NotFound();
        
        var book = await _ctx.Books.FindAsync(dto.BookId);
        if (book == null) return BadRequest("Book not found");
        
        copy.BookId = dto.BookId;
        await _ctx.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var copy = await _ctx.Copies.FindAsync(id);
        if (copy == null) return NotFound();
        _ctx.Copies.Remove(copy);
        await _ctx.SaveChangesAsync();
        return NoContent();
    }
}
