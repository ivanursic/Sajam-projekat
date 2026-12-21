using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class VisitorsController
{
    private readonly VisitorsDAO _visitors;
    private readonly AddressesDAO _addresses;
    private readonly BooksDAO _books;
    private readonly PurchasesDAO _purchases;

    public VisitorsController(VisitorsDAO visitors, AddressesDAO addresses, BooksDAO books, PurchasesDAO purchases)
    {
        _visitors = visitors;
        _addresses = addresses;
        _books = books;
        _purchases = purchases;
    }

    public List<Visitor> GetAllVisitors()
    {
        return _visitors.GetAllVisitors();
    }

    public Visitor? GetVisitorById(int id)
    {
        return _visitors.GetVisitorById(id);
    }

    public Address? GetAddress(Visitor visitor)
    {
        return _addresses.GetAddressById(visitor.AddressId);
    }

    public void Add(Visitor visitor, Address address)
    {
        visitor.AddressId = _addresses.GetOrAddAddress(address).Id;
        _visitors.AddVisitor(visitor);
    }

    public void Update(Visitor visitor, Address address)
    {
        Visitor? oldVisitor = _visitors.GetVisitorById(visitor.Id);
        if (oldVisitor == null) return;

        // Ovi podaci se ne menjaju u formi, pa se prenose iz starog posetioca
        visitor.AverageReviewRating = oldVisitor.AverageReviewRating;
        visitor.PurchaseIds = oldVisitor.PurchaseIds;
        visitor.WishlistBookIds = oldVisitor.WishlistBookIds;

        visitor.AddressId = _addresses.GetOrAddAddress(address).Id;
        _visitors.UpdateVisitor(visitor);
    }

    // Posetilac se ne sme obrisati ako ga neka kupovina ili knjiga i dalje koristi
    // (isto pravilo kao u VisitorConsoleView)
    public bool IsInUse(int visitorId)
    {
        return _purchases.GetAllPurchases().Any(p => p.VisitorId == visitorId) ||
               _books.GetAllBooks().Any(b =>
                   b.PurchasedByVisitorIds.Contains(visitorId) ||
                   b.WishlistedByVisitorIds.Contains(visitorId));
    }

    public void Delete(int visitorId)
    {
        _visitors.RemoveVisitor(visitorId);
    }

    public void Save()
    {
        _visitors.Save();
        _addresses.Save();
    }

    public void Subscribe(IObserver observer)
    {
        _visitors.VisitorSubject.Subscribe(observer);
    }
}
