using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class PublishersController
{
    private readonly PublishersDAO _publishers;
    private readonly AuthorsDAO _authors;

    public PublishersController(PublishersDAO publishers, AuthorsDAO authors)
    {
        _publishers = publishers;
        _authors = authors;
    }

    public List<Publisher> GetAllPublishers()
    {
        return _publishers.GetAllPublishers();
    }

    public Author? GetHeadAuthor(Publisher publisher)
    {
        return _authors.GetAllAuthors().Find(a => a.Id == publisher.HeadAuthorId);
    }

    public void Save()
    {
        _publishers.Save();
    }

    public void Subscribe(IObserver observer)
    {
        _publishers.PublisherSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _publishers.PublisherSubject.Unsubscribe(observer);
    }
}
