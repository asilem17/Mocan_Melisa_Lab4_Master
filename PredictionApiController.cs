using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mocan_Melisa_Lab4_Master
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredictionApiController : ControllerBase
    {
    
        private readonly Data.AppDbContext _context;
        public PredictionApiController(Data.AppDbContext context)
        {
            _context = context;
    }
    [HttpGet]
        public IActionResult GetPredictionHistory()
        {
            var history = _context.PredictionHistories.ToList();
            return Ok(history);
        }
        [HttpDelete]
        public IActionResult DeletePredictionById(int id)
        {
            var prediction = _context.PredictionHistories.Find(id);
            if (prediction == null)
            {
                return NotFound();
            }
            _context.PredictionHistories.Remove(prediction);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
