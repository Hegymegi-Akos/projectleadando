using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt13A_API.Models;

namespace Projekt13A_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RendelesekController : ControllerBase
{
    private readonly KisallatWebshopContext _context;

    public RendelesekController(KisallatWebshopContext context)
    {
        _context = context;
    }

    // GET: api/Rendelesek
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Rendelesek>>> GetRendelesek()
    {
        var rendelesek = await _context.Rendelesek
            .Include(r => r.Felhasznalo)
            .Include(r => r.RendelesTeteleks)
            .OrderByDescending(r => r.Letrehozva)
            .ToListAsync();

        return Ok(rendelesek);
    }

    // GET: api/Rendelesek/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Rendelesek>> GetRendeles(ulong id)
    {
        var rendeles = await _context.Rendelesek
            .Include(r => r.Felhasznalo)
            .Include(r => r.RendelesTeteleks)
                .ThenInclude(t => t.Termek)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rendeles == null)
        {
            return NotFound();
        }

        return Ok(rendeles);
    }

    // GET: api/Rendelesek/felhasznalo/1
    [HttpGet("felhasznalo/{felhasznaloId}")]
    public async Task<ActionResult<IEnumerable<Rendelesek>>> GetRendelesekByFelhasznalo(ulong felhasznaloId)
    {
        var rendelesek = await _context.Rendelesek
            .Where(r => r.FelhasznaloId == felhasznaloId)
            .Include(r => r.RendelesTeteleks)
            .OrderByDescending(r => r.Letrehozva)
            .ToListAsync();

        return Ok(rendelesek);
    }

    // GET: api/Rendelesek/szam/R-2024-001
    [HttpGet("szam/{rendelesszam}")]
    public async Task<ActionResult<Rendelesek>> GetRendelesBySzam(string rendelesszam)
    {
        var rendeles = await _context.Rendelesek
            .Include(r => r.RendelesTeteleks)
                .ThenInclude(t => t.Termek)
            .FirstOrDefaultAsync(r => r.RendelésSzam == rendelesszam);

        if (rendeles == null)
        {
            return NotFound();
        }

        return Ok(rendeles);
    }

    // POST: api/Rendelesek
    [HttpPost]
    public async Task<ActionResult<Rendelesek>> PostRendeles(Rendelesek rendeles)
    {
        _context.Rendelesek.Add(rendeles);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRendeles), new { id = rendeles.Id }, rendeles);
    }

    // PUT: api/Rendelesek/5/statusz
    [HttpPut("{id}/statusz")]
    public async Task<IActionResult> PutRendelesStatusz(ulong id, [FromBody] string statusz)
    {
        var rendeles = await _context.Rendelesek.FindAsync(id);

        if (rendeles == null)
        {
            return NotFound();
        }

        rendeles.Statusz = statusz;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PUT: api/Rendelesek/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRendeles(ulong id, Rendelesek rendeles)
    {
        if (id != rendeles.Id)
        {
            return BadRequest("ID mismatch");
        }

        _context.Entry(rendeles).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RendelesExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/Rendelesek/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRendeles(ulong id)
    {
        var rendeles = await _context.Rendelesek.FindAsync(id);

        if (rendeles == null)
        {
            return NotFound();
        }

        _context.Rendelesek.Remove(rendeles);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool RendelesExists(ulong id) => _context.Rendelesek.Any(e => e.Id == id);
}
