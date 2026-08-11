using LibraryCatalog.Models;
using LibraryCatalog.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _bookRepository;

    public BooksController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // GET: api/books
    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAll()
    {
        var books = await _bookRepository.GetAllAsync();
        return Ok(books);
    }

    // GET: api/books/id
    [HttpGet("get-book/{id}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
            return NotFound();

        return Ok(book);
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Book book)
    {
        book.Id = 0;
        await _bookRepository.AddAsync(book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    // PUT: api/books/5
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] Book book)
    {
        if (id != book.Id)
            return BadRequest("ID në URL nuk përputhet me ID e librit.");

        var existing = await _bookRepository.GetByIdIncludingDeletedAsync(id);
        if (existing is null)
            return NotFound();

        await _bookRepository.UpdateAsync(book);
        return NoContent();
    }
    
    

    // DELETE: api/books/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _bookRepository.GetByIdAsync(id);
        if (existing is null)
            return NotFound();

        await _bookRepository.DeleteAsync(id);
        return NoContent();
    }
    
    
}