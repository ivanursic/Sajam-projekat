using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Po uzoru na VehicleDTO sa vežbi 8 (ValidationExample)
    public class VisitorDTO : INotifyPropertyChanged, IDataErrorInfo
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

        private DateTime? dateOfBirth;
        public DateTime? DateOfBirth
        {
            get
            {
                return dateOfBirth;
            }
            set
            {
                if (value != dateOfBirth)
                {
                    dateOfBirth = value;
                    OnPropertyChanged("DateOfBirth");
                }
            }
        }

        private string phoneNumber = string.Empty;
        public string PhoneNumber
        {
            get
            {
                return phoneNumber;
            }
            set
            {
                if (value != phoneNumber)
                {
                    phoneNumber = value;
                    OnPropertyChanged("PhoneNumber");
                }
            }
        }

        private string email = string.Empty;
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        // Broj se čuva kao tekst da bi validacija uhvatila i slučaj kad korisnik unese slova
        private string membershipYear = string.Empty;
        public string MembershipYear
        {
            get
            {
                return membershipYear;
            }
            set
            {
                if (value != membershipYear)
                {
                    membershipYear = value;
                    OnPropertyChanged("MembershipYear");
                }
            }
        }

        private string status = "Redovan";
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

        private string street = string.Empty;
        public string Street
        {
            get
            {
                return street;
            }
            set
            {
                if (value != street)
                {
                    street = value;
                    OnPropertyChanged("Street");
                    OnPropertyChanged("Address");
                }
            }
        }

        private string number = string.Empty;
        public string Number
        {
            get
            {
                return number;
            }
            set
            {
                if (value != number)
                {
                    number = value;
                    OnPropertyChanged("Number");
                    OnPropertyChanged("Address");
                }
            }
        }

        private string city = string.Empty;
        public string City
        {
            get
            {
                return city;
            }
            set
            {
                if (value != city)
                {
                    city = value;
                    OnPropertyChanged("City");
                    OnPropertyChanged("Address");
                }
            }
        }

        private string country = string.Empty;
        public string Country
        {
            get
            {
                return country;
            }
            set
            {
                if (value != country)
                {
                    country = value;
                    OnPropertyChanged("Country");
                }
            }
        }

        // Adresa spojena u jedan tekst, za prikaz u tabeli
        public string Address
        {
            get
            {
                return Street + " " + Number + " " + City;
            }
        }

        public string Error => string.Empty;

        private readonly Regex _membershipCardRegex = new Regex("^[A-ZŠĐČĆŽ]{2}-[0-9]+-[0-9]{4}$");
        private readonly Regex _phoneRegex = new Regex("^[0-9+/ -]{6,20}$");
        private readonly Regex _emailRegex = new Regex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "MembershipCardNumber")
                {
                    if (!_membershipCardRegex.IsMatch(MembershipCardNumber))
                        return "Format: SK-1-2023";
                }
                else if (columnName == "FirstName")
                {
                    return ValidateText(FirstName);
                }
                else if (columnName == "LastName")
                {
                    return ValidateText(LastName);
                }
                else if (columnName == "DateOfBirth")
                {
                    if (DateOfBirth == null)
                        return "Izaberite datum";
                    if (DateOfBirth >= DateTime.Today)
                        return "Datum mora biti u prošlosti";
                }
                else if (columnName == "PhoneNumber")
                {
                    if (!_phoneRegex.IsMatch(PhoneNumber))
                        return "Unesite ispravan broj telefona";
                }
                else if (columnName == "Email")
                {
                    if (!_emailRegex.IsMatch(Email))
                        return "Format: ime@primer.com";
                    return ValidateText(Email);
                }
                else if (columnName == "MembershipYear")
                {
                    if (!int.TryParse(MembershipYear, out int year) || year <= 0)
                        return "Unesite pozitivan ceo broj";
                }
                else if (columnName == "Street")
                {
                    return ValidateText(Street);
                }
                else if (columnName == "Number")
                {
                    return ValidateText(Number);
                }
                else if (columnName == "City")
                {
                    return ValidateText(City);
                }
                else if (columnName == "Country")
                {
                    return ValidateText(Country);
                }

                return string.Empty;
            }
        }

        // Znak | razdvaja podatke u datoteci, pa se ne sme naći u tekstu
        private string ValidateText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Polje je obavezno";
            if (text.Contains('|'))
                return "Znak | nije dozvoljen";
            return string.Empty;
        }

        private readonly string[] _validatedProperties =
        {
            "MembershipCardNumber", "FirstName", "LastName", "DateOfBirth", "PhoneNumber", "Email",
            "MembershipYear", "Street", "Number", "City", "Country"
        };

        public bool IsValid
        {
            get
            {
                foreach (string property in _validatedProperties)
                {
                    if (this[property] != string.Empty)
                        return false;
                }

                return true;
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
            dateOfBirth = visitor.DateOfBirth;
            phoneNumber = visitor.PhoneNumber;
            email = visitor.Email;
            membershipYear = visitor.MembershipYear.ToString();
            status = visitor.Status == VisitorStatus.VIP ? "VIP" : "Redovan";

            if (visitorAddress != null)
            {
                street = visitorAddress.Street;
                number = visitorAddress.Number;
                city = visitorAddress.City;
                country = visitorAddress.Country;
            }
        }

        // Poziva se samo kad je IsValid tačno
        public Visitor ToVisitor()
        {
            return new Visitor
            {
                Id = Id,
                MembershipCardNumber = MembershipCardNumber,
                FirstName = FirstName.Trim(),
                LastName = LastName.Trim(),
                DateOfBirth = DateOfBirth!.Value,
                PhoneNumber = PhoneNumber.Trim(),
                Email = Email,
                MembershipYear = int.Parse(MembershipYear),
                Status = Status == "VIP" ? VisitorStatus.VIP : VisitorStatus.Regular
            };
        }

        public Address ToAddress()
        {
            return new Address
            {
                Street = Street.Trim(),
                Number = Number.Trim(),
                City = City.Trim(),
                Country = Country.Trim()
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));

                // Posle svake izmene proverava se da li dugme "Potvrdi" može da se klikne
                PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
        }
    }
}
