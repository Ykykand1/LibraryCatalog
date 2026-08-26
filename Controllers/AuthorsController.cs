using LibraryCatalog.Models;
using LibraryCatalog.Models.AuthorDTO;
using LibraryCatalog.Repositories;
using LibraryCatalog.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet("all-authors")]
    public async Task<ActionResult<List<GetAuthorDto>>> GetAll()
    {
        var result  = await _authorService.GetAllAsync();
        return Ok(result.Data);
    }

    [HttpGet("author/{id}")]
    public async Task<ActionResult<GetAuthorDto>> GetById(int id)
    {
      var result  = await _authorService.GetByIdAsync(id);
      if (!result.Success)
          return NotFound(result.ErrorMessage);
      return Ok(result.Data);
    }
    

    [HttpPost("create-author")]
    public async Task<ActionResult> Create([FromBody] CreateAuthorDto authorDto)
    {
      var result = await _authorService.CreateAsync(authorDto);
      if (!result.Success)
          return BadRequest(result.ErrorMessage);
      return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result.Data);
    }

    [HttpPut("update/{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateAuthorDto authorDto)
    {
        var existingAuthor = await _authorService.GetByIdAsync(id);
        if (!existingAuthor.Success)
            return NotFound(existingAuthor.ErrorMessage);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _authorService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result.ErrorMessage);
        return NoContent();
    }
}