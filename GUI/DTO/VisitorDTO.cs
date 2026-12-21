using System.ComponentModel;
using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Po uzoru na VehicleDTO sa vežbi 8 (ValidationExample)
    public class VisitorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string membershipCardNumber = string.Empty;
        public string MembershipCardNumber
        {
            get
            {
                return membershipCardNumber;
            }
            set
            {
                if (value != membershipCardNumber)
                {
                    membershipCardNumber = value;
                    OnPropertyChanged("MembershipCardNumber");
                }
            }
        }

        private string firstName = string.Empty;
        public string FirstName
        {
            get
            {
                return firstName;
            }
            set
            {
                if (value != firstName)
                {
                    firstName = value;
                    OnPropertyChanged("FirstName");
                }
            }
        }

        private string lastName = string.Empty;
        public string LastName
        {
            get
            {
                return lastName;
            }
            set
            {
                if (value != lastName)
                {
                    lastName = value;
                    OnPropertyChanged("LastName");
                }
            }
        }

        private string address = string.Empty;
        public string Address
        {
            get
            {
                return address;
            }
            set
            {
                if (value != address)
                {
                    address = value;
                    OnPropertyChanged("Address");
                }
            }
        }

        private string status = string.Empty;
        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        public VisitorDTO()
        {
        }

        public VisitorDTO(Visitor visitor, Address? visitorAddress)
        {
            Id = visitor.Id;
            membershipCardNumber = visitor.MembershipCardNumber;
            firstName = visitor.FirstName;
            lastName = visitor.LastName;
            status = visitor.Status == VisitorStatus.VIP ? "VIP" : "Redovan";

            if (visitorAddress != null)
                address = visitorAddress.Street + " " + visitorAddress.Number + " " + visitorAddress.City;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}
