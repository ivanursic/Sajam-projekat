using System;
using System.ComponentModel;
using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Po uzoru na VehicleDTO sa vežbi 8 (ValidationExample)
    public class AuthorDTO : INotifyPropertyChanged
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

        // Za izbor autora u formi za knjigu
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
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
            email = author.Email;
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
