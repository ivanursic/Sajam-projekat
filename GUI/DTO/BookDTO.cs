using System.ComponentModel;
using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Po uzoru na VehicleDTO sa vežbi 8 (ValidationExample)
    public class BookDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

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

        private double price;
        public double Price
        {
            get
            {
                return price;
            }
            set
            {
                if (value != price)
                {
                    price = value;
                    OnPropertyChanged("Price");
                }
            }
        }

        private int publicationYear;
        public int PublicationYear
        {
            get
            {
                return publicationYear;
            }
            set
            {
                if (value != publicationYear)
                {
                    publicationYear = value;
                    OnPropertyChanged("PublicationYear");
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

        public BookDTO()
        {
        }

        public BookDTO(Book book)
        {
            Id = book.Id;
            isbn = book.ISBN;
            title = book.Title;
            price = book.Price;
            publicationYear = book.PublicationYear;
            genre = book.Genre;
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
