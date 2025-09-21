using BromoAirAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BromoAirAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BandaraController : ControllerBase
    {
        private readonly BandaraContext context;
        public BandaraController(BandaraContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bandara>>> getBandara()
        {
            if(context.Bandara == null)
            {
                return NoContent();
            }

            return await context.Bandara.ToListAsync();
        }

        [HttpGet("{id}/JadwalPenerbangan")]
        public async Task<ActionResult<IEnumerable<JadwalPenerbangan>>> getJadwalPenerbangan(int id)
        {
            var bandara = await context.Bandara.Include(f => f.jadwalPenerbangan).Where(f => f.Id == id).ToListAsync();
            if (bandara == null)
            {
                return NotFound();
            }

            return Ok(bandara);
        }

        [HttpPost]
        public async Task<ActionResult<Bandara>> PostBadara(Bandara bandara)
        {
            context.Bandara.Add(bandara);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(getBandara), new { id = bandara.Id }, bandara);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Bandara>> PutBandara(int id, Bandara bandara)
        {
            if(id != bandara.Id)
            {
                return BadRequest();
            }

            var existingbandara = await context.Bandara.FindAsync(id);
            if (existingbandara == null)
            {
                return NotFound();
            }
            context.Entry(existingbandara).CurrentValues.SetValues(bandara);

            try
            {
                await context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "ADA YANG SALAH");
            }

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Bandara>> DeleteBandara(int id)
        {
            if(context.Bandara == null)
            {
                return NotFound();
            }

            var bandara = await context.Bandara.FindAsync(id);

            if(bandara is null)
            {
                return NotFound();
            }
            context.Bandara.Remove(bandara);
            context.SaveChangesAsync();
            return NoContent();
        }

    }
}
