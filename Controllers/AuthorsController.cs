using LibraryOnline.Data;
using LibraryOnline.DTO;
using LibraryOnline.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryOnline.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryContext _ctx;

    public AuthorsController(LibraryContext ctx)
    {
        _ctx = ctx;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var authors = await _ctx.Authors.OrderBy(a => a.Id).ToListAsync();
        var dtos = authors.Select(a => new AuthorDto
        {
            Id = a.Id,
            First_name = a.FirstName,
            Last_name = a.LastName
        }).ToList();
        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get([FromRoute] string id)
    {
        long parsedId;
        if (!long.TryParse(id, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedId))
        {
            if (double.TryParse(id, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double idDouble))
            {
                parsedId = (long)idDouble;
                if (parsedId > int.MaxValue || parsedId < int.MinValue || idDouble > long.MaxValue || idDouble < long.MinValue)
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }
        
        if (parsedId > int.MaxValue || parsedId < int.MinValue)
        {
            return NotFound();
        }
        
        var author = await _ctx.Authors.FindAsync((int)parsedId);
        if (author == null) return NotFound();
        
        var dto = new AuthorDto
        {
            Id = author.Id,
            First_name = author.FirstName,
            Last_name = author.LastName
        };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AuthorCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var author = new Author
        {
            FirstName = dto.First_name,
            LastName = dto.Last_name
        };
        
        _ctx.Authors.Add(author);
        await _ctx.SaveChangesAsync();
        
        var responseDto = new AuthorDto
        {
            Id = author.Id,
            First_name = author.FirstName,
            Last_name = author.LastName
        };
        
        return CreatedAtAction(nameof(Get), new { id = author.Id }, responseDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] string id, [FromBody] AuthorUpdateDto dto)
    {
        if (string.IsNullOrEmpty(dto.First_name) && string.IsNullOrEmpty(dto.Last_name))
        {
        }
        
        long parsedRouteId;
        if (!long.TryParse(id, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedRouteId))
        {
            if (double.TryParse(id, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double idDouble))
            {
                parsedRouteId = (long)idDouble;
                if (parsedRouteId > int.MaxValue || parsedRouteId < int.MinValue || idDouble > long.MaxValue || idDouble < long.MinValue)
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }
        
        long parsedBodyId = 0;
        if (dto.Id.HasValue)
        {
            var idElement = dto.Id.Value;
            string idStr;
            
            if (idElement.ValueKind == System.Text.Json.JsonValueKind.Number)
            {
                if (idElement.TryGetInt64(out long longVal))
                {
                    parsedBodyId = longVal;
                }
                else if (idElement.TryGetDouble(out double doubleVal))
                {
                    parsedBodyId = (long)doubleVal;
                }
                else
                {
                    idStr = idElement.GetRawText();
                    if (!long.TryParse(idStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedBodyId))
                    {
                        if (double.TryParse(idStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double bodyDouble))
                        {
                            parsedBodyId = (long)bodyDouble;
                        }
                    }
                }
            }
            else
            {
                idStr = idElement.GetString() ?? idElement.GetRawText();
                if (!long.TryParse(idStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedBodyId))
                {
                    if (double.TryParse(idStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double bodyDouble))
                    {
                        parsedBodyId = (long)bodyDouble;
                    }
                }
            }
            
            if (parsedRouteId != parsedBodyId) return BadRequest("ID in URL does not match ID in body");
        }
        
        if (parsedRouteId > int.MaxValue || parsedRouteId < int.MinValue)
        {
            return NotFound();
        }
        
        var author = await _ctx.Authors.FindAsync((int)parsedRouteId);
        if (author == null) return NotFound();
        
        author.FirstName = dto.First_name;
        author.LastName = dto.Last_name;
        
        await _ctx.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        long parsedId;
        if (!long.TryParse(id, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedId))
        {
            if (double.TryParse(id, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double idDouble))
            {
                parsedId = (long)idDouble;
                if (parsedId > int.MaxValue || parsedId < int.MinValue || idDouble > long.MaxValue || idDouble < long.MinValue)
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }
        
        if (parsedId > int.MaxValue || parsedId < int.MinValue)
        {
            return NotFound();
        }
        
        var author = await _ctx.Authors.FindAsync((int)parsedId);
        if (author == null) return NotFound();
        _ctx.Authors.Remove(author);
        await _ctx.SaveChangesAsync();
        return NoContent();
    }
}
