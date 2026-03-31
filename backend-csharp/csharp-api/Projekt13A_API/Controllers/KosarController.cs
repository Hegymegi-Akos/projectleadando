using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt13A_API.Models;

namespace Projekt13A_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KosarController : ControllerBase
{
    private readonly KisallatWebshopContext _context;

    public KosarController(KisallatWebshopContext context)
    {
        _context = context;
    }

    // GET: api/Kosar/felhasznalo/1
    [HttpGet("felhasznalo/{felhasznaloId}")]
    public async Task<ActionResult<IEnumerable<Kosar>>> GetKosar(ulong felhasznaloId)
    {
        var kosar = await _context.Kosar
            .Where(k => k.FelhasznaloId == felhasznaloId)
            .Include(k => k.Termek)
            .ToListAsync();

        return Ok(kosar);
    }

    // POST: api/Kosar
    [HttpPost]
    public async Task<ActionResult<Kosar>> PostKosarTetel(Kosar kosar)
    {
        var meglevo = await _context.Kosar
            .FirstOrDefaultAsync(k => k.FelhasznaloId == kosar.FelhasznaloId && k.TermekId == kosar.TermekId);

        if (meglevo != null)
        {
            meglevo.Mennyiseg += kosar.Mennyiseg;
            await _context.SaveChangesAsync();
            return Ok(meglevo);
        }

        _context.Kosar.Add(kosar);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetKosar), new { felhasznaloId = kosar.FelhasznaloId }, kosar);
    }

    // PUT: api/Kosar/felhasznalo/1/termek/5
    [HttpPut("felhasznalo/{felhasznaloId}/termek/{termekId}")]
    public async Task<IActionResult> PutKosarTetel(ulong felhasznaloId, uint termekId, Kosar kosar)
    {
        if (felhasznaloId != kosar.FelhasznaloId || termekId != kosar.TermekId)
        {
            return BadRequest("ID mismatch");
        }

        var meglevo = await _context.Kosar
            .FirstOrDefaultAsync(k => k.FelhasznaloId == felhasznaloId && k.TermekId == termekId);

        if (meglevo == null)
        {
            return NotFound();
        }

        meglevo.Mennyiseg = kosar.Mennyiseg;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Kosar/felhasznalo/1/termek/5
    [HttpDelete("felhasznalo/{felhasznaloId}/termek/{termekId}")]
    public async Task<IActionResult> DeleteKosarTetel(ulong felhasznaloId, uint termekId)
    {
        var kosar = await _context.Kosar
            .FirstOrDefaultAsync(k => k.FelhasznaloId == felhasznaloId && k.TermekId == termekId);

        if (kosar == null)
        {
            return NotFound();
        }

        _context.Kosar.Remove(kosar);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Kosar/felhasznalo/1
    [HttpDelete("felhasznalo/{felhasznaloId}")]
    public async Task<IActionResult> DeleteKosarAll(ulong felhasznaloId)
    {
        var tetelek = await _context.Kosar
            .Where(k => k.FelhasznaloId == felhasznaloId)
            .ToListAsync();

        _context.Kosar.RemoveRange(tetelek);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
