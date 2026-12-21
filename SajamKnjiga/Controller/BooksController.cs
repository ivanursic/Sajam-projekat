using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class BooksController
{
    private readonly BooksDAO _books;

    public BooksController(BooksDAO books)
    {
        _books = books;
    }

    public List<Book> GetAllBooks()
    {
        return _books.GetAllBooks();
    }

    public void Save()
    {
        _books.Save();
    }

    public void Subscribe(IObserver observer)
    {
        _books.BookSubject.Subscribe(observer);
    }
}
