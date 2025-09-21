using BromoAirAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BromoAirAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaksiHeaderController : ControllerBase
    {
        private readonly TransaksiHeaderContext context;

        public TransaksiHeaderController(TransaksiHeaderContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransaksiHeader>>> getTransaksi()
        {
            if(context.TransaksiHeader == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, "Data not found");
            }

            return await context.TransaksiHeader.ToListAsync();
        }
    }
}
