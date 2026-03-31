using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt13A_API.Models;

namespace Projekt13A_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AlkategoriakController : ControllerBase
{
    private readonly KisallatWebshopContext _context;

    public AlkategoriakController(KisallatWebshopContext context)
    {
        _context = context;
    }

    // GET: api/Alkategoriak
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Alkategoriak>>> GetAlkategoriak()
    {
        return await _context.Alkategoriak
            .Include(a => a.Kategoria)
            .OrderBy(a => a.Sorrend)
            .ToListAsync();
    }

    // GET: api/Alkategoriak/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Alkategoriak>> GetAlkategoria(ushort id)
    {
        var alkategoria = await _context.Alkategoriak
            .Include(a => a.Kategoria)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (alkategoria == null)
        {
            return NotFound();
        }

        return Ok(alkategoria);
    }

    // GET: api/Alkategoriak/slug/kutyaelesel
    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<Alkategoriak>> GetAlkategoriaBySlug(string slug)
    {
        var alkategoria = await _context.Alkategoriak
            .Include(a => a.Kategoria)
            .FirstOrDefaultAsync(a => a.Slug == slug);

        if (alkategoria == null)
        {
            return NotFound();
        }

        return Ok(alkategoria);
    }

    // GET: api/Alkategoriak/kategoria/3
    [HttpGet("kategoria/{kategoriaId}")]
    public async Task<ActionResult<IEnumerable<Alkategoriak>>> GetAlkategoriakByKategoria(byte kategoriaId)
    {
        var alkategoriak = await _context.Alkategoriak
            .Where(a => a.KategoriaId == kategoriaId)
            .OrderBy(a => a.Sorrend)
            .ToListAsync();

        return Ok(alkategoriak);
    }

    // POST: api/Alkategoriak
    [HttpPost]
    public async Task<ActionResult<Alkategoriak>> PostAlkategoria(Alkategoriak alkategoria)
    {
        _context.Alkategoriak.Add(alkategoria);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAlkategoria), new { id = alkategoria.Id }, alkategoria);
    }

    // PUT: api/Alkategoriak/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutAlkategoria(ushort id, Alkategoriak alkategoria)
    {
        if (id != alkategoria.Id)
        {
            return BadRequest("ID mismatch");
        }

        _context.Entry(alkategoria).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AlkategoriaExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/Alkategoriak/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAlkategoria(ushort id)
    {
        var alkategoria = await _context.Alkategoriak
            .Include(a => a.Termekeks)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (alkategoria == null)
        {
            return NotFound();
        }

        if (alkategoria.Termekeks.Any())
        {
            return BadRequest("Az alkategóriához termékek tartoznak, először töröld azokat.");
        }

        _context.Alkategoriak.Remove(alkategoria);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AlkategoriaExists(ushort id) => _context.Alkategoriak.Any(e => e.Id == id);
}
