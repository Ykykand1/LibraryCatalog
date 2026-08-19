using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

//Perdorim Task per operacione asinkrone 
//asinkrone-> ekzekutohen disa operacione ne te njejten koh 
//kur nje operacion kerkon kohe "pushon" dhe lirone thread-in
//sinkrone-> ekzekutohen nje operacion ne kohe dhe liron thread-in kur mbaron
public interface IAuthorRepository
{
    //shfaqim te tere autoret
    Task<List<Author>> GetAllAsync();
    //shfaqim nje autor sipas id
    Task<Author?> GetByIdAsync(int id);
    //shfaqim autor sipas emrit te tij
    Task<Author?> GetByNameAsync(string name);
    //shtojme autor
    Task AddAsync(Author author);
    //perditesojme te dhenat e autorit
    Task UpdateAsync(Author author);
    //fshijme autor sipas id
    Task DeleteAsync(int id);
}