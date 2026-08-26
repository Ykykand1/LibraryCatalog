using LibraryCatalog.Models;
using LibraryCatalog.Models.BookDTO;
using LibraryCatalog.Repositories;


namespace LibraryCatalog.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly Repositories.IAuthorRepository _authorService;

    public BookService(IBookRepository bookRepository, Repositories.IAuthorRepository authorService)
    {
        _bookRepository = bookRepository;
        _authorService = authorService;
    }

    public async Task<ServiceResult<GetBookDto>> CreateAsync(CreateBookDto book)
    {
        var author = await _authorService.GetByNameAsync(book.AuthorName);
        if (author is null)
            return ServiceResult<GetBookDto>.Fail($"Autori '{book.AuthorName}' nuk ekziston.");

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

        return ServiceResult<GetBookDto>.Ok(response);
    }

    public async Task<ServiceResult<PagedResult<GetBookDto>>> GetAllAsync(int pageNumber, int pageSize)
    {
        var (books ,totalCount ) = await _bookRepository.GetPagedAsync(pageNumber, pageSize);
        var list = new List<GetBookDto>();
        foreach (var book in books)
        {
            var author = await _authorService.GetByIdAsync(book.AuthorId);
            list.Add(new GetBookDto
            {
                Id = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                AuthorName = author.Name,
                Genre = book.Genre,
                PublishedYear = book.PublishedYear,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            });
        }

        var result = new PagedResult<GetBookDto>
        {
            Items = list,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        return ServiceResult<PagedResult<GetBookDto>>.Ok(result);
    }

    public async Task<ServiceResult<List<GetBookDto>>> GetByAuthorNameAsync(string authorName)
    {
        var author = await _authorService.GetByNameAsync(authorName);
        if (author is null)
            return ServiceResult<List<GetBookDto>>.Fail($"Autori '{authorName}' nuk ekziston.");
        
        var books = await _bookRepository.GetByAuthorIdAsync(author.Id);
        var list = new List<GetBookDto>();
        foreach (var book in books)
        {
            list.Add( new GetBookDto
            {
                Id = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                Genre = book.Genre,
                PublishedYear = book.PublishedYear,
                AuthorName = author.Name,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt,
            });
        } 
        return ServiceResult<List<GetBookDto>>.Ok(list);
    }

    public async Task<ServiceResult<GetBookDto>> GetByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
            return ServiceResult<GetBookDto>.Fail($"Libri me id {id} nuk ekziston");

        var author = await _authorService.GetByNameAsync(book.AuthorName);
        if (author is null)
            return ServiceResult<GetBookDto>.Fail($"Autori me emer {book.AuthorName} nuk ekziston");

        var response = new GetBookDto
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            Genre = book.Genre,
            PublishedYear = book.PublishedYear,
            AuthorName = book.AuthorName,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
        
        return ServiceResult<GetBookDto>.Ok(response);
    }

    public async Task<ServiceResult<bool>> UpdateAsync(int id, UpdateBookDto dto)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id);
        if (existingBook is null)
            return ServiceResult<bool>.Fail($"Libri me id {id}, nuk ekziton");
        
        existingBook.Title = dto.Title;
        existingBook.PublishedYear = dto.PublishedYear;
        existingBook.Isbn = dto.Isbn;
        existingBook.Genre = dto.Genre;
        existingBook.AuthorName = dto.AuthorName;
        existingBook.UpdatedAt = DateTime.UtcNow;
        
        await _bookRepository.UpdateAsync(existingBook);
        return ServiceResult<bool>.Ok(true);        
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id);
        if (existingBook is null)
            return ServiceResult<bool>.Fail($"Libri me id {id} nuk ekziston");

        await _bookRepository.DeleteAsync(existingBook.Id);
        return ServiceResult<bool>.Ok(true);
    }
}