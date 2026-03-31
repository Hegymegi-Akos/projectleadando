using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt13A_API.Models;

namespace Projekt13A_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TermekVelemenyekController : ControllerBase
{
    private readonly KisallatWebshopContext _context;

    public TermekVelemenyekController(KisallatWebshopContext context)
    {
        _context = context;
    }

    // GET: api/TermekVelemenyek
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TermekVelemenyek>>> GetTermekVelemenyek()
    {
        return await _context.TermekVelemenyek
            .Include(v => v.Termek)
            .Include(v => v.Felhasznalo)
            .OrderByDescending(v => v.Datum)
            .ToListAsync();
    }

    // GET: api/TermekVelemenyek/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TermekVelemenyek>> GetTermekVelemeny(ulong id)
    {
        var velemeny = await _context.TermekVelemenyek
            .Include(v => v.Termek)
            .Include(v => v.Felhasznalo)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (velemeny == null)
        {
            return NotFound();
        }

        return Ok(velemeny);
    }

    // GET: api/TermekVelemenyek/termek/5
    [HttpGet("termek/{termekId}")]
    public async Task<ActionResult<IEnumerable<TermekVelemenyek>>> GetVelemenyekByTermek(uint termekId)
    {
        var velemenyek = await _context.TermekVelemenyek
            .Where(v => v.TermekId == termekId && v.Elfogadva == true)
            .OrderByDescending(v => v.Datum)
            .ToListAsync();

        return Ok(velemenyek);
    }

    // POST: api/TermekVelemenyek
    [HttpPost]
    public async Task<ActionResult<TermekVelemenyek>> PostTermekVelemeny(TermekVelemenyek velemeny)
    {
        _context.TermekVelemenyek.Add(velemeny);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTermekVelemeny), new { id = velemeny.Id }, velemeny);
    }

    // PUT: api/TermekVelemenyek/5/elfogad
    [HttpPut("{id}/elfogad")]
    public async Task<IActionResult> ElfogadVelemeny(ulong id)
    {
        var velemeny = await _context.TermekVelemenyek.FindAsync(id);

        if (velemeny == null)
        {
            return NotFound();
        }

        velemeny.Elfogadva = true;
        velemeny.Ellenorzott = true;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PUT: api/TermekVelemenyek/5/elutasit
    [HttpPut("{id}/elutasit")]
    public async Task<IActionResult> ElutasitVelemeny(ulong id)
    {
        var velemeny = await _context.TermekVelemenyek.FindAsync(id);

        if (velemeny == null)
        {
            return NotFound();
        }

        velemeny.Elfogadva = false;
        velemeny.Ellenorzott = true;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/TermekVelemenyek/5/segitett
    [HttpPost("{id}/segitett")]
    public async Task<IActionResult> SegitettSzavazas(ulong id, [FromQuery] bool igen)
    {
        var velemeny = await _context.TermekVelemenyek.FindAsync(id);

        if (velemeny == null)
        {
            return NotFound();
        }

        if (igen)
            velemeny.SegitettIgen = (velemeny.SegitettIgen ?? 0) + 1;
        else
            velemeny.SegitettNem = (velemeny.SegitettNem ?? 0) + 1;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/TermekVelemenyek/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTermekVelemeny(ulong id)
    {
        var velemeny = await _context.TermekVelemenyek.FindAsync(id);

        if (velemeny == null)
        {
            return NotFound();
        }

        _context.TermekVelemenyek.Remove(velemeny);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
