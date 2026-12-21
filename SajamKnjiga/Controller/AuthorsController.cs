using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class AuthorsController
{
    private readonly AuthorsDAO _authors;
    private readonly AddressesDAO _addresses;

    public AuthorsController(AuthorsDAO authors, AddressesDAO addresses)
    {
        _authors = authors;
        _addresses = addresses;
    }

    public List<Author> GetAllAuthors()
    {
        return _authors.GetAllAuthors();
    }

    public void Add(Author author, Address address)
    {
        author.AddressId = _addresses.GetOrAddAddress(address).Id;
        _authors.AddAuthor(author);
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
