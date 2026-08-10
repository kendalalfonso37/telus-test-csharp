using Microsoft.AspNetCore.Mvc;

namespace TelusTest.Controllers
{
    [ApiController]
    [Route("api/quote")]
    public class QuoteController : ControllerBase
    {
        private readonly Data _data;

        public QuoteController(Data data)
        {
            _data = data;
        }

        [HttpGet("all")]
        public IActionResult GetAllQuotes()
        {
            return Ok(_data.Quotes);
        }

        [HttpGet("{id}")]
        public IActionResult GetQuoteById(int id)
        {
            if (id < 0 || id >= _data.Quotes.Count)
            {
                return NotFound();
            }

            return Ok(_data.Quotes[id]);
        }

        [HttpGet("author/{author}")]
        public IActionResult GetQuotesByAuthor(string author)
        {
            var quotes = _data.Quotes
                .Where(q => q.Author?.Contains(author, StringComparison.OrdinalIgnoreCase) == true)
                .ToList();
            return Ok(quotes);
        }
    }
}