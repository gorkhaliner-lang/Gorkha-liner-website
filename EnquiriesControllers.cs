
using Gorkhaliner.API.Data;
using Gorkhaliner.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gorkhaliner.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnquiriesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public EnquiriesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromBody] Enquiry enquiry)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            enquiry.Name = enquiry.Name.Trim();
            enquiry.Phone = enquiry.Phone.Trim();
            enquiry.CreatedAt = DateTime.UtcNow;

            _db.Enquiries.Add(enquiry);

            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Enquiry submitted successfully."
            });
        }
    }
}
