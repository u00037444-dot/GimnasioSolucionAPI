using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GimnasioSolucionAPI.Models;
using GimnasioSolucionAPI.Data;

[Route("api/[controller]")]
[ApiController]
public class PagoesController : ControllerBase
{
    private readonly GimnasioContext _context;
    public PagoesController(GimnasioContext context)
    {
        _context = context;
    }

    // GET: api/Pago
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pago>>> GetPago()
    {
        return await _context.Pagos.ToListAsync();
    }

    // GET: api/Pago/5
    [HttpGet("{pagoid}")]
    public async Task<ActionResult<Pago>> GetPago(int pagoid)
    {
        var pago = await _context.Pagos.FindAsync(pagoid);

        if (pago == null)
        {
            return NotFound();
        }

        return pago;
    }

    // PUT: api/Pago/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{pagoid}")]
    public async Task<IActionResult> PutPago(int? pagoid, Pago pago)
    {
        if (pagoid != pago.PagoId)
        {
            return BadRequest();
        }

        _context.Entry(pago).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PagoExists(pagoid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Pago
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Pago>> PostPago(Pago pago)
    {
        _context.Pagos.Add(pago);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPago", new { pagoid = pago.PagoId }, pago);
    }

    // DELETE: api/Pago/5
    [HttpDelete("{pagoid}")]
    public async Task<IActionResult> DeletePago(int? pagoid)
    {
        var pago = await _context.Pagos.FindAsync(pagoid);
        if (pago == null)
        {
            return NotFound();
        }

        _context.Pagos.Remove(pago);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PagoExists(int? pagoid)
    {
        return _context.Pagos.Any(e => e.PagoId == pagoid);
    }
}
