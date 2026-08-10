using LibraryCatalog.Models;
using LibraryCatalog.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavouritesController : ControllerBase
{
    private readonly IFavouriteBookRepository _favouriteBookRepository;

    //krijojme constructorin 
    public FavouritesController(IFavouriteBookRepository favouriteBookRepository)
    {
        _favouriteBookRepository = favouriteBookRepository;
    }
    //marrim librat preferuara te userit duke u bazuar te id e tij
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<Book>>> GetFavouritesByUserId(string userId)
    {
        var favourites = await _favouriteBookRepository.GetFavoritesByUserIdAsync(userId);
        //kthejme status 200 nqs librat gjenden
        return Ok(favourites);
    }

    //kontrollojme nqs ka libra te preferuara 
    [HttpGet("check")]
    //marrim parametrat ne query nepermjet [FromQuery]
    public async Task<ActionResult<bool>> IsFavourite([FromQuery] string userId, [FromQuery] int bookId)
    {
        var isFavourite = await _favouriteBookRepository.IsFavouriteBookAsync(userId, bookId);
        if(!isFavourite) 
            return BadRequest(isFavourite);
        return Ok(isFavourite);
    }

    //shtojme nje liber te ri ne favourites
    [HttpPost]
    //marrim parametrat nga query
    public async Task<ActionResult> AddFavouriteAsync([FromQuery] string userId, [FromQuery] int bookId)
    {
        //deklarojme nje var qe mban vlere bool nqs ka liber favourite   
        var existFav = await _favouriteBookRepository.IsFavouriteBookAsync(userId, bookId);
        if (existFav)
        {
            //kthejme nje BadRequest per te trg qe libri eshte tashme i preferuar
            return BadRequest("Libri tashme eshte favouritet nga useri");
        }
        //shtojme librin
        await _favouriteBookRepository.AddFavouriteAsync(userId, bookId);
        //kthejme nje status 200 per requstin
        return Ok("Libri u shtua me suskes");
    }

    [HttpDelete]
    public async Task<ActionResult> RemmoveFavourite([FromQuery] string userId, [FromQuery] int bookId)
    {
        await _favouriteBookRepository.RemoveFavouriteAsync(userId ,  bookId);
        return Ok("Libri u hoqe me sukses");
    }
}