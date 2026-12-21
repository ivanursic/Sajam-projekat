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

    public Address? GetAddress(Visitor visitor)
    {
        return _addresses.GetAddressById(visitor.AddressId);
    }

    public void Add(Visitor visitor, Address address)
    {
        visitor.AddressId = _addresses.GetOrAddAddress(address).Id;
        _visitors.AddVisitor(visitor);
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
