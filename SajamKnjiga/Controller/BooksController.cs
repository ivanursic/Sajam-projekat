using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class BooksController
{
    private readonly BooksDAO _books;
    private readonly AuthorsDAO _authors;
    private readonly PublishersDAO _publishers;
    private readonly VisitorsDAO _visitors;
    private readonly PurchasesDAO _purchases;

    public BooksController(BooksDAO books, AuthorsDAO authors, PublishersDAO publishers, VisitorsDAO visitors, PurchasesDAO purchases)
    {
        _books = books;
        _authors = authors;
        _publishers = publishers;
        _visitors = visitors;
        _purchases = purchases;
    }

    public List<Book> GetAllBooks()
    {
        return _books.GetAllBooks();
    }

    public Book? GetBookById(int id)
    {
        return _books.GetBookById(id);
    }

    public List<Author> GetAllAuthors()
    {
        return _authors.GetAllAuthors();
    }

    public List<Publisher> GetAllPublishers()
    {
        return _publishers.GetAllPublishers();
    }

    public void Add(Book book)
    {
        _books.AddBook(book);
        SynchronizeBookReferences(book);
    }

    public void Update(Book book)
    {
        Book? oldBook = _books.GetBookById(book.Id);
        if (oldBook == null) return;

        // Ovi podaci se ne menjaju u formi, pa se prenose iz stare knjige
        book.AuthorIds = oldBook.AuthorIds;
        book.PurchasedByVisitorIds = oldBook.PurchasedByVisitorIds;
        book.WishlistedByVisitorIds = oldBook.WishlistedByVisitorIds;

        _books.UpdateBook(book);
        SynchronizeBookReferences(book);
    }

    // Knjiga se ne sme obrisati ako ju je neko kupio ili je ima na listi želja
    // (isto pravilo kao u BookConsoleView)
    public bool IsInUse(int bookId)
    {
        return _purchases.GetAllPurchases().Any(p => p.BookId == bookId) ||
               _visitors.GetAllVisitors().Any(v => v.WishlistBookIds.Contains(bookId));
    }

    public void Delete(int bookId)
    {
        Book? book = _books.GetBookById(bookId);
        if (book == null) return;

        // Bez autora i izdavača (-1), pa se knjiga sklanja iz svih njihovih lista
        _books.RemoveBook(bookId);
        book.AuthorIds = new List<int>();
        book.PublisherId = -1;
        SynchronizeBookReferences(book);
    }

    // Autor i izdavač takođe čuvaju listu svojih knjiga, pa se i te liste ažuriraju
    // (isto kao u BookConsoleView)
    private void SynchronizeBookReferences(Book book)
    {
        foreach (Author author in _authors.GetAllAuthors())
        {
            if (book.AuthorIds.Contains(author.Id))
            {
                if (!author.BookIds.Contains(book.Id)) author.BookIds.Add(book.Id);
            }
            else
            {
                author.BookIds.Remove(book.Id);
            }

            _authors.UpdateAuthor(author);
        }

        foreach (Publisher publisher in _publishers.GetAllPublishers())
        {
            if (publisher.Id == book.PublisherId)
            {
                if (!publisher.BookIds.Contains(book.Id)) publisher.BookIds.Add(book.Id);
            }
            else
            {
                publisher.BookIds.Remove(book.Id);
            }

            publisher.AuthorIds = _books.GetAllBooks()
                .Where(b => b.PublisherId == publisher.Id)
                .SelectMany(b => b.AuthorIds)
                .Append(publisher.HeadAuthorId)
                .Distinct()
                .ToList();

            _publishers.UpdatePublisher(publisher);
        }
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
