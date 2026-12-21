using System.Collections.Generic;
using System.Linq;
using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for EditBook.xaml
    /// Po uzoru na AddVehicle sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class EditBook : Window
    {
        public BookDTO Book { get; set; }
        public List<PublisherDTO> Publishers { get; set; }
        public string AuthorNames { get; set; }

        private readonly BooksController booksController;

        public EditBook(BooksController booksController, Book book)
        {
            InitializeComponent();

            Book = new BookDTO(book);
            this.booksController = booksController;

            // Lista izdavača za izbor u formi
            Publishers = new List<PublisherDTO>();
            foreach (Publisher publisher in booksController.GetAllPublishers())
                Publishers.Add(new PublisherDTO(publisher, null));

            // Imena svih autora knjige, samo za prikaz
            AuthorNames = string.Join(", ", booksController.GetAllAuthors()
                .Where(a => book.AuthorIds.Contains(a.Id))
                .Select(a => a.FirstName + " " + a.LastName));

            DataContext = this;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Book.IsValid)
            {
                booksController.Update(Book.ToBook());
                Close();
            }
            else
            {
                MessageBox.Show("Knjiga nije izmenjena. Nisu sva polja ispravno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
