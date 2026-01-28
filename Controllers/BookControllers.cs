using Microsoft.AspNetCore.Mvc; 
using Books.Models;
using Books.Services;

namespace Books.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok(BookServices.Instance.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = BookServices.Instance.GetById(id);
            if (book == null)
                return NotFound("Buku tidak ditemukan");
            return Ok(book);
        }


        [HttpPost]
        public IActionResult CreateStudent(Book book)
        {
            try
            {
                var newBook = BookServices.Instance.Add(book);
                return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id },
                newBook);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            try
            {
                var success = BookServices.Instance.Update(id, updatedBook);
                if (!success) return NotFound("Buku tidak ditemukan");
                return Ok("Data Buku berhasil diupdate");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var success = BookServices.Instance.Delete(id);
            if (!success) return NotFound("Buku tidak ditemukan");
            return Ok("Buku berhasil dihapus");
        }
    }
}


