using LibraryCatalog.Models;
using LibraryCatalog.Models.BookDTO;
using LibraryCatalog.Repositories;
using LibraryCatalog.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
  

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }
    
    //POST
    [HttpPost("create-book")]
    public async Task<ActionResult> Create([FromBody] CreateBookDto book)
    {
       var result = await _bookService.CreateAsync(book);
       if (!result.Success)
           return BadRequest(result.ErrorMessage);
       
       return  CreatedAtAction(nameof(GetById) , new { id = result.Data!.Id }, result.Data);
    }
    
    // GET: api/books
    [HttpGet("all-books")]
    public async Task<ActionResult<PagedResult<GetBookDto>>> GetAll([FromQuery] int pageNumber = 1 , [FromQuery] int pageSize = 10)
    {
        var result = await _bookService.GetAllAsync(pageNumber, pageSize);
        return Ok(result.Data);
    }


    [HttpGet("by-author-name/{authorName}")]
    public async Task<ActionResult<List<GetBookDto>>> GetByAuthorName(string authorName)
    {
        var result = await _bookService.GetByAuthorNameAsync(authorName);
        if(!result.Success)
            return BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }
    
    
        
    [HttpGet("{id}")]
    public async Task<ActionResult<GetBookDto>> GetById(int id)
    {
        var result = await _bookService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result.ErrorMessage);
        
        return Ok(result.Data);
    }

  
    // PUT: api/books/5
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateBookDto dto)
    {
        var  result = await _bookService.UpdateAsync(id, dto);
        if (!result.Success)
            return BadRequest(result.ErrorMessage);
        return NoContent();
    }
    
    

    // DELETE: api/books/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _bookService.DeleteAsync(id);
        if (!result.Success)
            return BadRequest(result.ErrorMessage);
        return NoContent();
    }
        
    
}