using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Po uzoru na VehicleDTO sa vežbi 8 (ValidationExample)
    public class BookDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        // Brojevi za prikaz u tabeli
        public double Price { get; set; }
        public int PublicationYear { get; set; }

        private string isbn = string.Empty;
        public string ISBN
        {
            get
            {
                return isbn;
            }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("ISBN");
                }
            }
        }

        private string title = string.Empty;
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (value != title)
                {
                    title = value;
                    OnPropertyChanged("Title");
                }
            }
        }

        private string genre = string.Empty;
        public string Genre
        {
            get
            {
                return genre;
            }
            set
            {
                if (value != genre)
                {
                    genre = value;
                    OnPropertyChanged("Genre");
                }
            }
        }

        // Brojevi iz forme se čuvaju kao tekst da bi validacija uhvatila i slučaj kad korisnik unese slova
        private string priceText = string.Empty;
        public string PriceText
        {
            get
            {
                return priceText;
            }
            set
            {
                if (value != priceText)
                {
                    priceText = value;
                    OnPropertyChanged("PriceText");
                }
            }
        }

        private string publicationYearText = string.Empty;
        public string PublicationYearText
        {
            get
            {
                return publicationYearText;
            }
            set
            {
                if (value != publicationYearText)
                {
                    publicationYearText = value;
                    OnPropertyChanged("PublicationYearText");
                }
            }
        }

        private string pageCountText = string.Empty;
        public string PageCountText
        {
            get
            {
                return pageCountText;
            }
            set
            {
                if (value != pageCountText)
                {
                    pageCountText = value;
                    OnPropertyChanged("PageCountText");
                }
            }
        }

        private int? authorId;
        public int? AuthorId
        {
            get
            {
                return authorId;
            }
            set
            {
                if (value != authorId)
                {
                    authorId = value;
                    OnPropertyChanged("AuthorId");
                }
            }
        }

        private int? publisherId;
        public int? PublisherId
        {
            get
            {
                return publisherId;
            }
            set
            {
                if (value != publisherId)
                {
                    publisherId = value;
                    OnPropertyChanged("PublisherId");
                }
            }
        }

        public string Error => string.Empty;

        private readonly Regex _isbnRegex = new Regex("^[0-9]+(-[0-9X]+)*$");
        private readonly Regex _priceRegex = new Regex("^[0-9]+([.,][0-9]{1,2})?$");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "ISBN")
                {
                    if (!_isbnRegex.IsMatch(ISBN))
                        return "Format: 978-44";
                }
                else if (columnName == "Title")
                {
                    return ValidateText(Title);
                }
                else if (columnName == "Genre")
                {
                    return ValidateText(Genre);
                }
                else if (columnName == "PriceText")
                {
                    if (!_priceRegex.IsMatch(PriceText) || ParsePrice() <= 0)
                        return "Unesite pozitivan broj, npr. 899,50";
                }
                else if (columnName == "PublicationYearText")
                {
                    if (!int.TryParse(PublicationYearText, out int year) || year <= 0 || year > DateTime.Today.Year)
                        return "Unesite ispravnu godinu";
                }
                else if (columnName == "PageCountText")
                {
                    if (!int.TryParse(PageCountText, out int pageCount) || pageCount <= 0)
                        return "Unesite pozitivan ceo broj";
                }
                else if (columnName == "AuthorId")
                {
                    if (AuthorId == null)
                        return "Izaberite autora";
                }
                else if (columnName == "PublisherId")
                {
                    if (PublisherId == null)
                        return "Izaberite izdavača";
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

        // Cena može da se unese i sa zarezom i sa tačkom
        private double ParsePrice()
        {
            return double.Parse(PriceText.Replace(',', '.'), CultureInfo.InvariantCulture);
        }

        private readonly string[] _validatedProperties =
        {
            "ISBN", "Title", "Genre", "PriceText", "PublicationYearText", "PageCountText", "AuthorId", "PublisherId"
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

        public BookDTO()
        {
        }

        public BookDTO(Book book)
        {
            Id = book.Id;
            Price = book.Price;
            PublicationYear = book.PublicationYear;

            isbn = book.ISBN;
            title = book.Title;
            genre = book.Genre;
            priceText = book.Price.ToString(CultureInfo.InvariantCulture);
            publicationYearText = book.PublicationYear.ToString();
            pageCountText = book.PageCount.ToString();
            publisherId = book.PublisherId;

            if (book.AuthorIds.Count > 0)
                authorId = book.AuthorIds[0];
        }

        // Poziva se samo kad je IsValid tačno
        public Book ToBook()
        {
            return new Book
            {
                Id = Id,
                ISBN = ISBN,
                Title = Title.Trim(),
                Genre = Genre.Trim(),
                Price = ParsePrice(),
                PublicationYear = int.Parse(PublicationYearText),
                PageCount = int.Parse(PageCountText),
                AuthorIds = new List<int> { AuthorId!.Value },
                PublisherId = PublisherId!.Value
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
