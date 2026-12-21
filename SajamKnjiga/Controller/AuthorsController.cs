using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class AuthorsController
{
    private readonly AuthorsDAO _authors;
    private readonly AddressesDAO _addresses;
    private readonly PublishersDAO _publishers;
    private readonly BooksDAO _books;

    public AuthorsController(AuthorsDAO authors, AddressesDAO addresses, PublishersDAO publishers, BooksDAO books)
    {
        _authors = authors;
        _addresses = addresses;
        _publishers = publishers;
        _books = books;
    }

    public List<Author> GetAllAuthors()
    {
        return _authors.GetAllAuthors();
    }

    public Author? GetAuthorById(int id)
    {
        return _authors.GetAuthorById(id);
    }

    public Address? GetAddress(Author author)
    {
        return _addresses.GetAddressById(author.AddressId);
    }

    public bool IsHeadAuthor(int authorId)
    {
        return _publishers.GetAllPublishers().Any(p => p.HeadAuthorId == authorId);
    }

    public void Add(Author author, Address address)
    {
        author.AddressId = _addresses.GetOrAddAddress(address).Id;
        _authors.AddAuthor(author);
    }

    public void Update(Author author, Address address)
    {
        Author? oldAuthor = _authors.GetAuthorById(author.Id);
        if (oldAuthor == null) return;

        // Lista knjiga se ne menja u ovoj formi, pa se prenosi iz starog autora
        author.BookIds = oldAuthor.BookIds;

        author.AddressId = _addresses.GetOrAddAddress(address).Id;
        _authors.UpdateAuthor(author);
    }

    // Autor se ne sme obrisati ako ga neka knjiga ili izdavač i dalje koristi
    // (isto pravilo kao u AuthorConsoleView)
    public bool IsInUse(int authorId)
    {
        return _books.GetAllBooks().Any(b => b.AuthorIds.Contains(authorId)) ||
               _publishers.GetAllPublishers().Any(p =>
                   p.HeadAuthorId == authorId ||
                   p.AuthorIds.Contains(authorId));
    }

    public void Delete(int authorId)
    {
        _authors.RemoveAuthor(authorId);
    }

    public void Save()
    {
        _authors.Save();
        _addresses.Save();
    }

    public void Subscribe(IObserver observer)
    {
        _authors.AuthorSubject.Subscribe(observer);
    }
}
