using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

// Po uzoru na VehiclesController sa vežbi 8 (ValidationExample)
public class VisitorsController
{
    private readonly VisitorsDAO _visitors;
    private readonly AddressesDAO _addresses;

    public VisitorsController(VisitorsDAO visitors, AddressesDAO addresses)
    {
        _visitors = visitors;
        _addresses = addresses;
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
