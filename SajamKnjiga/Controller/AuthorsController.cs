using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class AuthorsController
{
    private readonly AuthorsDAO _authors;

    public AuthorsController(AuthorsDAO authors)
    {
        _authors = authors;
    }

    public List<Author> GetAllAuthors()
    {
        return _authors.GetAllAuthors();
    }

    public void Save()
    {
        _authors.Save();
    }

    public void Subscribe(IObserver observer)
    {
        _authors.AuthorSubject.Subscribe(observer);
    }
}
