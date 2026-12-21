using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Po uzoru na VehicleDTO sa vežbi 8 (ValidationExample)
    public class AuthorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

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

        private string identityCardNumber = string.Empty;
        public string IdentityCardNumber
        {
            get
            {
                return identityCardNumber;
            }
            set
            {
                if (value != identityCardNumber)
                {
                    identityCardNumber = value;
                    OnPropertyChanged("IdentityCardNumber");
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
        private string yearsOfExperience = string.Empty;
        public string YearsOfExperience
        {
            get
            {
                return yearsOfExperience;
            }
            set
            {
                if (value != yearsOfExperience)
                {
                    yearsOfExperience = value;
                    OnPropertyChanged("YearsOfExperience");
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

        // Za izbor autora u formi za knjigu
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public string Error => string.Empty;

        private readonly Regex _identityCardRegex = new Regex("^[0-9]{9}$");
        private readonly Regex _phoneRegex = new Regex("^[0-9+/ -]{6,20}$");
        private readonly Regex _emailRegex = new Regex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "FirstName")
                {
                    return ValidateText(FirstName);
                }
                else if (columnName == "LastName")
                {
                    return ValidateText(LastName);
                }
                else if (columnName == "IdentityCardNumber")
                {
                    if (!_identityCardRegex.IsMatch(IdentityCardNumber))
                        return "Broj lične karte ima 9 cifara";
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
                else if (columnName == "YearsOfExperience")
                {
                    if (!int.TryParse(YearsOfExperience, out int years) || years < 0)
                        return "Unesite ceo broj, 0 ili veći";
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
            "FirstName", "LastName", "IdentityCardNumber", "DateOfBirth", "PhoneNumber", "Email",
            "YearsOfExperience", "Street", "Number", "City", "Country"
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

        public AuthorDTO()
        {
        }

        public AuthorDTO(Author author)
        {
            Id = author.Id;
            firstName = author.FirstName;
            lastName = author.LastName;
            identityCardNumber = author.IdentityCardNumber;
            dateOfBirth = author.DateOfBirth;
            phoneNumber = author.PhoneNumber;
            email = author.Email;
            yearsOfExperience = author.YearsOfExperience.ToString();
        }

        // Za formu za izmenu, gde je potrebna i adresa
        public AuthorDTO(Author author, Address? authorAddress) : this(author)
        {
            if (authorAddress != null)
            {
                street = authorAddress.Street;
                number = authorAddress.Number;
                city = authorAddress.City;
                country = authorAddress.Country;
            }
        }

        // Poziva se samo kad je IsValid tačno
        public Author ToAuthor()
        {
            return new Author
            {
                Id = Id,
                FirstName = FirstName.Trim(),
                LastName = LastName.Trim(),
                IdentityCardNumber = IdentityCardNumber,
                DateOfBirth = DateOfBirth!.Value,
                PhoneNumber = PhoneNumber.Trim(),
                Email = Email,
                YearsOfExperience = int.Parse(YearsOfExperience)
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
