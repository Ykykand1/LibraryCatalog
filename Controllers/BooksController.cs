using LibraryCatalog.Models;
using LibraryCatalog.Models.BookDTO;
using LibraryCatalog.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;

    public BooksController(IBookRepository bookRepository , IAuthorRepository authorRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
    }
    
    [HttpPost("create-book")]
    public async Task<ActionResult> Create([FromBody] CreateBookDto book)
    {
        var author = await _authorRepository.GetByNameAsync(book.AuthorName);
        if (author is null)
            return BadRequest($"Autori '{book.AuthorName}' nuk ekziston.");

        var createBook = new Book
        {
            Title = book.Title,
            AuthorId = author.Id,
            Genre = book.Genre,
            Isbn = book.Isbn,
            PublishedYear = book.PublishedYear,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false,
        };

        await _bookRepository.AddAsync(createBook);

        var response = new GetBookDto
        {
            Id = createBook.Id,
            Title = createBook.Title,
            Isbn = createBook.Isbn,
            PublishedYear = createBook.PublishedYear,
            Genre = createBook.Genre,
            AuthorName = author.Name,
            CreatedAt = createBook.CreatedAt,
            UpdatedAt = createBook.UpdatedAt,
        };

        return CreatedAtAction(nameof(GetById), new { id = createBook.Id }, response);
    }
    
    // GET: api/books
    [HttpGet("all-books")]
    public async Task<ActionResult<List<GetBookDto>>> GetAll()
    {
        var books = await _bookRepository.GetAllAsync();
        var result = new List<GetBookDto>();
        foreach (var book in books)
        {
            var author =  await _authorRepository.GetByIdAsync(book.AuthorId);
            if (author is null)
               return NotFound();
            
            var dtoBook = new GetBookDto
            {
                Id = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                AuthorName = author.Name,
                Genre = book.Genre,
                PublishedYear = book.PublishedYear,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt,
            };
            result.Add(dtoBook);
        }
        return Ok(result);
    }


    [HttpGet("by-author-name/{authorName}")]
    public async Task<ActionResult<List<GetBookDto>>> GetByAuthorName(string authorName)
    {
        var author = await _authorRepository.GetByNameAsync(authorName);
        if (author is null)
            return NotFound($"Autori '{authorName}' nuk ekziston.");
        
        var books = await _bookRepository.GetByAuthorIdAsync(author.Id);
        var result = new List<GetBookDto>();
        foreach (var book in books)
        {
            var dtoBook = new GetBookDto
            {
                Id = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                Genre = book.Genre, 
                PublishedYear = book.PublishedYear,
                AuthorName = author.Name,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt,
            };
            result.Add(dtoBook);
        }
        return Ok(result);
    }
    
    
        
    [HttpGet("{id}")]
    public async Task<ActionResult<GetBookDto>> GetById(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
            return NotFound();
        
        var author =  await _authorRepository.GetByIdAsync(book.AuthorId);
        if (author is null)
            return NotFound();

        var dtoBook = new GetBookDto
        {
           Id = book.Id,
           Title = book.Title,
           Isbn = book.Isbn,
           PublishedYear = book.PublishedYear,
           Genre = book.Genre,
           AuthorName = author.Name,
           CreatedAt = book.CreatedAt,
           UpdatedAt = book.UpdatedAt,
           
        };

        return Ok(dtoBook);
    }

  
    // PUT: api/books/5
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateBookDto dto)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id);
        if (existingBook is null)
            return NotFound();  

        var author = await _authorRepository.GetByIdAsync(existingBook.AuthorId);
        if (author is null)
            return NotFound();
        
        existingBook.Title = dto.Title;
        existingBook.Isbn = dto.Isbn;
        existingBook.PublishedYear = dto.PublishedYear;
        existingBook.Genre = dto.Genre;
        existingBook.AuthorName = dto.AuthorName;
        existingBook.UpdatedAt = DateTime.UtcNow;
        
        
        await _bookRepository.UpdateAsync(existingBook);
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
    
   
    
    // // DELETE: api/books/5
    // [HttpGet("context/{id}")]
    // public async Task<ActionResult> GetByContext(int id)
    // {
    //     var existing = await _bookRepository.GetByContextByIdAsync(id);
    //     if(existing is null)
    //         return NotFound();
    //     return Ok(existing);
    // }
    
    
}