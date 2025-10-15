using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeripheralStoreApi.Data;
using PeripheralStoreApi.Models;

namespace PeripheralStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeripheralsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PeripheralsController(AppDbContext db) => _db = db;

        // GET: api/peripherals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetPeripherals()
        {
            return await _db.Peripherals.ToListAsync();
        }

        // GET: api/peripherals/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Peripheral>> GetPeripheral(int id)
        {
            var peripheral = await _db.Peripherals.FindAsync(id);
            if (peripheral == null) return NotFound();
            return peripheral;
        }

        // POST: api/peripherals
        [HttpPost]
        public async Task<ActionResult<Peripheral>> CreatePeripheral([FromBody] Peripheral peripheral)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _db.Peripherals.Add(peripheral);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPeripheral), new { id = peripheral.Id }, peripheral);
        }

        // PUT: api/peripherals/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePeripheral(int id, [FromBody] Peripheral peripheral)
        {
            if (id != peripheral.Id) return BadRequest("Id mismatch");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _db.Peripherals.FindAsync(id);
            if (existing == null) return NotFound();

            // update fields
            existing.Name = peripheral.Name;
            existing.Category = peripheral.Category;
            existing.Price = peripheral.Price;
            existing.QuantityInStock = peripheral.QuantityInStock;
            existing.AddedDate = peripheral.AddedDate;

            _db.Entry(existing).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/peripherals/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePeripheral(int id)
        {
            var peripheral = await _db.Peripherals.FindAsync(id);
            if (peripheral == null) return NotFound();

            _db.Peripherals.Remove(peripheral);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
