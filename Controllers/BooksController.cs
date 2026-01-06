using LibraryOnline.Data;
using LibraryOnline.DTO;
using LibraryOnline.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryOnline.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks([FromQuery] int? authorId)
        {
            var query = _context.Books.Include(b => b.Author).AsQueryable();
            
            if (authorId.HasValue)
            {
                query = query.Where(b => b.AuthorId == authorId.Value);
            }
            
            var books = await query.ToListAsync();
            var dtos = books.Select(b => new BookReadDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                Author = new AuthorDto
                {
                    Id = b.Author.Id,
                    First_name = b.Author.FirstName,
                    Last_name = b.Author.LastName
                }
            }).ToList();
            
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook([FromRoute] string id)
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
            
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == (int)parsedId);
            if (book == null) return NotFound();
            
            var dto = new BookReadDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = new AuthorDto
                {
                    Id = book.Author.Id,
                    First_name = book.Author.FirstName,
                    Last_name = book.Author.LastName
                }
            };
            
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] BookCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var author = await _context.Authors.FindAsync(dto.AuthorId);
            if (author == null) return BadRequest("Author not found");
            
            var book = new Book
            {
                Title = dto.Title,
                Year = dto.Year,
                AuthorId = dto.AuthorId
            };
            
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            
            await _context.Entry(book).Reference(b => b.Author).LoadAsync();
            
            var responseDto = new BookReadDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = new AuthorDto
                {
                    Id = book.Author.Id,
                    First_name = book.Author.FirstName,
                    Last_name = book.Author.LastName
                }
            };
            
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, responseDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook([FromRoute] string id, [FromBody] BookUpdateDto dto)
        {
            if (string.IsNullOrEmpty(dto.Title))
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
            
            var book = await _context.Books.FindAsync((int)parsedRouteId);
            if (book == null) return NotFound();
            
            var author = await _context.Authors.FindAsync(dto.AuthorId);
            if (author == null) return BadRequest("Author not found");
            
            book.Title = dto.Title;
            book.Year = dto.Year;
            book.AuthorId = dto.AuthorId;
            
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook([FromRoute] string id)
        {
            if (!long.TryParse(id, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out long parsedId))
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
            
            var book = await _context.Books.FindAsync((int)parsedId);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}