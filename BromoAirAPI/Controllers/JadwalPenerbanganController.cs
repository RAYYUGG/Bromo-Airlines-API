using BromoAirAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BromoAirAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JadwalPenerbanganController : ControllerBase
    {
        private readonly BandaraContext context;

        public JadwalPenerbanganController(BandaraContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JadwalPenerbangan>>> getJadwal()
        {
            if (context.JadwalPenerbangan == null)
            {
                return BadRequest();
            }

            return await context.JadwalPenerbangan.ToListAsync();
        }

        [HttpGet("BandaraKeberangkatanID")]
        public async Task<ActionResult<IEnumerable<JadwalPenerbangan>>> getJadwal(int BandaraKeberangkatanID)
        {
            if(context.JadwalPenerbangan==null)
            {
                return BadRequest();
            } 

            var bandara = await context.JadwalPenerbangan.Where(f => f.BandaraKeberangkatanID == BandaraKeberangkatanID).Include(f => f.BandaraKebarangkatan).ToListAsync();

            return Ok(bandara);
        }
    }
}
