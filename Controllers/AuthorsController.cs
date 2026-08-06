using LibraryCatalog.Models;
using LibraryCatalog.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorsController(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Author>>> GetAll()
    {
        var authors = await _authorRepository.GetAllAsync();
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Author>> GetById(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author is null)
            return NotFound();

        return Ok(author);
    }
    
    //metoda dhe endpointi
    [HttpGet("search")]
    //FromQuery strg name -> merr name nga query string Url
    //ActionResult kthen nje ose disa kod HTTPz
    public async Task<ActionResult<List<Author>>> Search([FromQuery] string name)
    {
        var authors = await _authorRepository.GetAllAsync();
        var matches = authors
                //OrdinalIgnoreCase - injoron dallimin e shkrimeve
            .Where(a => a.Name.Contains(name , StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Ok(matches);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Author author)
    {
        author.Id = 0;
        await _authorRepository.AddAsync(author);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] Author author)
    {
        if (id != author.Id)
            return BadRequest("ID në URL nuk përputhet me ID e autorit.");

        var existing = await _authorRepository.GetByIdAsync(id);
        if (existing is null)
            return NotFound();

        await _authorRepository.UpdateAsync(author);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _authorRepository.GetByIdAsync(id);
        if (existing is null)
            return NotFound();

        await _authorRepository.DeleteAsync(id);
        return NoContent();
    }
}